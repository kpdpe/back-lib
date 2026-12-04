using Amazon.Lambda.Core;
using Amazon.Lambda.Model;
using Newtonsoft.Json;
using ScanPay.DataModel.Model;
using ScanPay.File.Model;
using ScanPay.Organization.Model;
using ScanPay.QRCode.Model;
using ScanPay.Utility.Model;
using ScanPay.Utility.Model.AWS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Ticket.Model
{
    public class TicketGenerator: BaseLambdaClass
    {
        protected List<PurchasedTicketItem> _ticketItems = new List<PurchasedTicketItem>();
        protected TicketOrder _order = null;
        
        // force explicit construction
        protected TicketGenerator()
            : base()
        {
        }

        public TicketGenerator(TicketOrder order, List<PurchasedTicketItem> ticketItems, ILambdaContext context)
            : base(context) 
        { 
            _ticketItems = ticketItems;
            _order = order;
        }

        protected async Task<Dictionary<string, object>> GetTicketTokensAsync(TicketOrder order, PurchasedTicketItem purchaseTicketItem, long numberOf, string qrcodeUrl) 
        {
            Dictionary<string, object> htblTokens = new Dictionary<string, object>();
            try
            {
                if (FormatValue.NotNull(purchaseTicketItem))
                {
                    DataModel.Model.Event ticketEvent = await TicketOperation.GetTicketEventAsync(order.PayeeAccountID, purchaseTicketItem.EventID, _context);
                    if (FormatValue.NotNull(ticketEvent))
                    {
                        string imageUrl = ticketEvent.ImageUrl;
                        
                        // if no image - use campaign image
                        if (FormatValue.EmptyValue(imageUrl)) 
                        {
                            if (FormatValue.NotEmptyValue(ticketEvent.CampaignID)) 
                            {
                                CampaignDb dbCampaign = await DbCRUD<CampaignDb>.ReadAsync(ticketEvent.CampaignID, _context);
                                if (FormatValue.NotNull(dbCampaign)) 
                                {
                                    imageUrl = dbCampaign.ImageUrl;
                                }
                            }
                        }

                        string locationAddress = $"{ticketEvent.Location.Street1}, {ticketEvent.Location.City}, {ticketEvent.Location.State} {ticketEvent.Location.PostalCode}";
                        htblTokens = new Dictionary<string, object>()
                        {
                            {ContentToken.TypeToToken(ContentToken.Type.NumberOf), $"{numberOf} of {purchaseTicketItem.Quantity}" + (purchaseTicketItem.AdmissionsPerTicket > 1 ? $" — Admits {purchaseTicketItem.AdmissionsPerTicket}" : "") },
                            {ContentToken.TypeToToken(ContentToken.Type.Organization), await OrganizationOperation.GetNameAsync(order.PayeeAccountID, _context)},
                            {ContentToken.TypeToToken(ContentToken.Type.Date), ticketEvent.EventDateTime?.ToString("MM/dd/yyyy") ?? ""},
                            {ContentToken.TypeToToken(ContentToken.Type.Time), ticketEvent.EventDateTime?.ToString("hh:mm:ss tt") ?? ""},
                            {ContentToken.TypeToToken(ContentToken.Type.QRCodeUrl), $"{qrcodeUrl}"},
                            {ContentToken.TypeToToken(ContentToken.Type.Eventname), $"{ticketEvent.Name}"},
                            {ContentToken.TypeToToken(ContentToken.Type.Locationname), $"{ticketEvent.LocationName}"},
                            {ContentToken.TypeToToken(ContentToken.Type.Address), $"{locationAddress}"},
                            {ContentToken.TypeToToken(ContentToken.Type.Ticketname), $"{purchaseTicketItem.TicketType.Name}"},
                            {ContentToken.TypeToToken(ContentToken.Type.PriceCategory), FormatValue.NotNull(purchaseTicketItem.PriceCategory) ? $"({purchaseTicketItem.PriceCategory.Name})" : ""},
                            {ContentToken.TypeToToken(ContentToken.Type.Price), FormatValue.NotNull(purchaseTicketItem.PriceCategory) ? $"${FormatValue.TwoDecimalPoints(purchaseTicketItem.PriceCategory.Price)}" : $"${FormatValue.TwoDecimalPoints(purchaseTicketItem.TicketType.Price)}"},
                            {ContentToken.TypeToToken(ContentToken.Type.Email), $"{order.Email}"},
                            {ContentToken.TypeToToken(ContentToken.Type.EventUrl), imageUrl },
                        };
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketGenerator::GetTicketToken", ex, _context);
                throw;
            }

            return htblTokens;
        }

        public async Task<string> GetTicketHtmlAsync(TicketOrder order, PurchasedTicketItem purchaseTicketItem, long numberOf, string qrcodeUrl)
        {
            string ticketHtml = "";
            try
            {
                Dictionary<string, object> htblTokens = await GetTicketTokensAsync(order, purchaseTicketItem, numberOf, qrcodeUrl);
                if (FormatValue.NotNull(htblTokens))
                {
                    ticketHtml = await ContentOperation.GetHtmlContentAsync(MessageTemplate.NameToString(MessageTemplate.Name.Ticket), htblTokens, _context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketGenerator::GetTicketHtmlAsync", ex, _context);
                throw;
            }

            return ticketHtml;
        }

        protected async Task SaveToDbAsync(string accountID, string qrCodeID, string qrCodeType, string docType, string bucket, string key, FileAttributes fileAttributes)
        {
            if (FormatValue.NotNull(fileAttributes))
            {
                if (FormatValue.NotEmptyValue(key))
                {
                    // Create dbitem
                    DocumentDb dbItem = new DocumentDb()
                    {
                        DocumentID = qrCodeID,
                        AccountID = accountID,
                        CreateDate = DateTime.UtcNow,
                        Type = docType,
                        TypeID = qrCodeID,
                        Bucket = bucket,
                        Key = key,
                        Url = fileAttributes.Url,
                        Uri = fileAttributes.Uri,
                        Size = fileAttributes.Size, 
                        Runway = GetAlias(_context)
                    };

                    await DbCRUD<DocumentDb>.CreateAsync(dbItem, _context);

                }
            }
        }

        public async Task<string> UploadHtmlToS3Async(string accountID, string ticketID, string html, string qrCodeType, string folder = "document")
        {
            string ticketUrl = "";
            try
            {
                if (FormatValue.NotNull(ticketID))
                {
                    TicketHtmlFileLocation s3Location = new TicketHtmlFileLocation(accountID, ticketID, _context);
                    string bucketHtmlFile = s3Location.GetBucket();
                    string keyHtmlFile = s3Location.GetKey();

                    // format the key to match document uploading so it can reuse to move html to the targeted bucket.
                    UploadFileRequest request = new UploadFileRequest()
                    {
                        Bucket = bucketHtmlFile,
                        Key = keyHtmlFile,
                        FileContent = html
                    };

                    InvokeResponse response = await InvokeAsync("scanpay_upload_file", JsonConvert.SerializeObject(request), _context);
                    if (FormatValue.NotNull(response))
                    {
                        string payload = MemoryStreamToString(response.Payload);
                        if (FormatValue.NotEmptyValue(payload))
                        {
                            UploadFileResponse uploadResponse = JsonConvert.DeserializeObject<UploadFileResponse>(payload);
                            if (FormatValue.NotNull(uploadResponse))
                            {
                                TicketFileLocation fileLocation = new TicketFileLocation(accountID, ticketID, _context);
                                ticketUrl = fileLocation.GetUrl();
                                string bucketPDF = fileLocation.GetBucket();
                                string keyPDF = fileLocation.GetKey();
                                string fileType = fileLocation.FileType;

                                FileAttributes attributes = new FileAttributes()
                                {
                                    Bucket = bucketPDF,
                                    Key = keyPDF,
                                    Type = fileType,
                                    Url = ticketUrl,
                                    Uri = S3CloudStorage.FormatObjectUri(bucketPDF, keyPDF)
                                };

                                DocumentDb dbDocument = await DbCRUD<DocumentDb>.ReadAsync(ticketID, _context);
                                if (FormatValue.IsNull(dbDocument))
                                {
                                    // only write to db if it's new... otherwise just replace the poster.  
                                    await SaveToDbAsync(accountID, ticketID, qrCodeType, fileType,
                                        S3CloudStorage.GetContentBucket(_context), keyPDF, attributes);
                                }
                            }
                        }
                    }
                }
                else
                {
                    throw ResponseStatusFactory.BadRequest($"Invalid ID encountered. You must specified an ID.");
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error($"TicketGenerator::UploadHtmlToS3Async", ex, _context);
                throw;
            }

            return ticketUrl;
        }

        protected async Task RefreshOrderItemsCacheAsync(string orderID)
        {
            List<TicketOrderItem> orderItems = await TicketOperation.GetOrderItemsAsync(orderID, _context, false);
            if (FormatValue.NotNull(orderItems))
            {
                // is it in memcached?
                List<TicketOrderItem> orderItemsCache = MemcachedStore.Get<List<TicketOrderItem>>(
                    MemcachedStore.GetCacheKey(MemcachedStore.TICKET_ORDER_ITEMS_FORMAT_KEY, orderID), _context);

                if (FormatValue.IsNull(orderItemsCache))
                {
                    // not in cache, add it
                    MemcachedStore.AddOrUpdate<List<TicketOrderItem>>(
                         MemcachedStore.GetCacheKey(MemcachedStore.TICKET_ORDER_ITEMS_FORMAT_KEY, orderID), orderItems, _context);
                }

                // force order_info to reload by deleting it.  
                MemcachedStore.Delete(
                    MemcachedStore.GetCacheKey(MemcachedStore.TICKET_ORDER_INFO_RESPONSE_FORMAT_KEY, orderID), _context);
            }
        }

        public async Task<List<PurchasedTicket>> DoItAsync() 
        {
            List <PurchasedTicket> tickets = new List<PurchasedTicket> ();

            if (FormatValue.NotNull(_ticketItems)) 
            {
                string ticketOwnerID = TicketAssetOwner.Resolve(_order.PayerAccountID, _order.PayeeAccountID);
                string ticketUrl = "https://gogiveanywhere.com/ticket?ticketid=";
                string runway = GetAlias(_context);
                if (RunwayType.StringToType(runway) != RunwayType.Type.Prod) 
                {
                    ticketUrl = "https://stage.gogiveanywhere.com/ticket?ticketid=";
                }

                foreach(PurchasedTicketItem item in _ticketItems) 
                {
                    // make unique ticket for each number of ticket item 
                    for (long numberOf = 1; numberOf <= item.Quantity; numberOf++)
                    {
                        string ticketID = $"{item.TicketOrderItemID}_{numberOf}";
                        GenerateQRCodeRequest generateRequest = new GenerateQRCodeRequest()
                        {
                            Data = $"{ticketUrl}{ticketID}"
                        };

                        // make ticket qrcode -- https://gogiveanywhere.com/ticket/{ticket_id}, where ticket_id = ticketorderitemid:<numberof>
                        string base64QRCode = await QRCodeOperation.GenerateQRCodeAsync(generateRequest, _context);

                        // upload and get url 
                        if (FormatValue.NotEmptyValue(base64QRCode))
                        {
                            // upload the qrcode image -- CHECK THIS 
                            UploadImageRequest requestUploadImage = new UploadImageRequest()
                            {
                                AccountID = ticketOwnerID,
                                Type = ImageType.TypeToString(ImageType.Type.Ticket),
                                TypeID = ticketID,
                                Image = base64QRCode,
                            };

                            ImageFileAttributes imgAttributes = await FileOperation.UploadImageAsync(requestUploadImage, _context);
                            if (FormatValue.NotNull(imgAttributes))
                            {
                                string qrcodeUrl = imgAttributes.Url;

                                // ticket html
                                string html = await GetTicketHtmlAsync(_order, item, numberOf, qrcodeUrl);

                                // upload html
                                if (FormatValue.NotEmptyValue(html))
                                {
                                    // upload the html to bucket with trigger to convert html to pdf
                                    string ticketPDFUrl = await UploadHtmlToS3Async(ticketOwnerID, ticketID, html, QRCodeTypes.TypeToString(QRCodeTypes.Type.Ticket, _context));

                                    // update event ticket in the order
                                    TicketOrderItemDb dbTicketOrderItem = await DbCRUD<TicketOrderItemDb>.ReadAsync(item.TicketOrderItemID, _context);
                                    if (FormatValue.NotNull(dbTicketOrderItem))
                                    {
                                        Dictionary<long, EventTicket> dictTickets = dbTicketOrderItem.EventTickets;
                                        string ticketTypeDisplay = FormatValue.IsNull(item.PriceCategory) ? $"{item.TicketType.Name} - {item.TicketType.Label}" : $"{item.TicketType.Name} - {item.TicketType.Label} ({item.PriceCategory.Name})";

                                        EventTicket eventTicket = null;
                                        if (!dictTickets.ContainsKey(numberOf-1))
                                        {
                                            eventTicket = new EventTicket()
                                            {
                                                TicketUrl = ticketPDFUrl,
                                                TicketStatus = StatusStateType.StatusToString(StatusStateType.Type.Created),
                                                EventDate = item.TicketEvent.EventDateTime,
                                                NumberOf = numberOf,
                                                Quantity = dbTicketOrderItem.Quantity,
                                                AdmissionsPerTicket = Math.Max(1, dbTicketOrderItem.AdmissionsPerTicket),
                                                Price = dbTicketOrderItem.Price,
                                                EventTicketID = item.TicketEvent.EventID,
                                                LastUpdated = DateTime.UtcNow,
                                                PurchaseDate = DateTime.UtcNow,
                                                TicketEvent = item.TicketEvent.Name,
                                                Campaign = item.TicketEvent.CampaignName,
                                                CampaignID = item.TicketEvent.CampaignID,
                                                LocationName = item.TicketEvent.LocationName,
                                                Location = item.TicketEvent.Location,
                                                TicketType = ticketTypeDisplay + (item.AdmissionsPerTicket > 1 ? $" — Admits {item.AdmissionsPerTicket}" : ""),
                                                TicketNumber = await TicketOperation.GenerateTicketNumberAsync(ticketID, _context)
                                            };

                                            dictTickets.Add(numberOf - 1, eventTicket);
                                        }
                                        else
                                        {
                                            eventTicket = dictTickets[numberOf - 1];
                                            eventTicket.TicketUrl = ticketPDFUrl;
                                            if (_order.SponsorshipPurchase == null)
                                                eventTicket.TicketStatus = StatusStateType.StatusToString(StatusStateType.Type.Created);
                                            dictTickets[numberOf - 1] = eventTicket;
                                        }

                                        // update ticket order item
                                        await DbCRUD<TicketOrderItemDb>.UpdateAsync(item.TicketOrderItemID, _context, put: () =>
                                            new TicketOrderItemDb
                                            {
                                                EventTickets = dictTickets,
                                                LastUpdate = DefaultValue.UtcNow()
                                            });
                                    }

                                    PurchasedTicket ticket = new PurchasedTicket()
                                    {
                                        NumberOf = numberOf,
                                        PDFUrl = ticketPDFUrl,
                                        Quantity = item.Quantity,
                                        TicketID = $"{item.TicketOrderItemID}_{numberOf}",
                                        TicketType = item.TicketType.Name,
                                        PriceCategory = FormatValue.NotNull(item.PriceCategory) ? item.PriceCategory.Name : "",
                                        TicketEvent = item.TicketEvent.Name
                                    };

                                    tickets.Add(ticket);
                                }
                            }
                        }
                    }
                }

                // refresh order items
                await RefreshOrderItemsCacheAsync(_order.TicketOrderID);
            }

            return tickets;
        }
    }
}
