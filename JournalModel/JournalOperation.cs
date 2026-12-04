using Amazon.DynamoDBv2.Model;
using Amazon.Lambda.Core;
using ScanPay.DataModel.Model;
using ScanPay.Utility.Model;
using System;
using System.Collections.Generic;
using System.Data.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static ScanPay.Utility.Model.ResponseStatusException;

namespace ScanPay.Journal.Model
{
    public class JournalOperation : BaseLambdaClass
    {
        public static async Task RecordTransactionAsync(RecordTransactionRequest request, ILambdaContext context)
        {

            try
            {
                if (FormatValue.NotNull(request)) 
                {
                    string transactionID = FormatValue.NotEmptyValue(request.TransactionID) ? request.TransactionID : FormatValue.NewID();
                    PaymentTransactionDb dbPaymentTransaction = new PaymentTransactionDb()
                    {
                        TransactionID = transactionID,
                        TotalAmount = request.Amount + request.FeeAmount,
                        PaymentAmount = request.Amount,
                        EntryType = request.EntryType,
                        FeeAmount = request.FeeAmount,
                        FeeType = request.FeeType,
                        Notes = request.Notes,
                        PayeeAccountID = request.PayeeAccountID,
                        PayerAccountID = request.PayerAccountID,
                        PaymentMethod = request.PaymentMethod,
                        PaymentSource = request.PaymentSource,
                        ReferenceID = request.ReferenceID,
                        Runway = GetAlias(context),
                        TransactionType = request.TransactionType,
                        TransactionTypeID = request.TransactionTypeID,
                        YearMonth = FormatValue.GetYearMonth(DefaultValue.UtcNow()),
                        Year = FormatValue.GetYear(DefaultValue.UtcNow()),
                        PayerEmail = request.PayerEmail,
                        StatusState = request.Status,
                        PaymentRecord = request.PaymentRecord,
                    };

                    await DbCRUD<PaymentTransactionDb>.CreateAsync(dbPaymentTransaction, context);
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("JournalOperation::RecordTransactionAsync", ex, context);
                throw;
            }
        }

        public static async Task<List<BankActivity>> GetBankDebitActivitiesAsync(string accountID, long year, long month, ILambdaContext context)
        {
            List<BankActivity> bankActivities = new List<BankActivity>();
            try
            {
                if (year > 0)
                {
                    if (year > DateTime.Now.Year)
                    {
                        throw ResponseStatusFactory.BadRequest("Invalid year specified.");
                    }
                }

                if (month > 0)
                {
                    if (month > 12)
                    {
                        throw ResponseStatusFactory.BadRequest("Invalid month specified.");
                    }
                }

                bool yearOnly = false;
                string duration = "";
                if ((year == 0) && (month == 0))
                {
                    // use current month - none specified
                    duration = "";
                }
                else if ((year > 0) && (month == 0))
                {
                    // use current month - year specified
                    DateTime date = new DateTime((int)year, 1, 1);
                    duration = FormatValue.GetYear(date);
                    yearOnly = true;
                }
                else if ((year > 0) && (month > 0))
                {
                    // use current month - year and month specified
                    DateTime date = new DateTime((int)year, (int)month, 1);
                    duration = FormatValue.GetYearMonth(date);
                }
                else
                {
                    // use current month - year and month specified
                    DateTime date = new DateTime(DateTime.Now.Year, (int)month, 1);
                    duration = FormatValue.GetYearMonth(date);
                }

                if (FormatValue.NotEmptyValue(accountID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>()
                    {
                        { ":v_AccountID", new AttributeValue(accountID)},
                    };

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "PaymentTransaction",
                        IndexName = "PayerAccountID-index",
                        KeyConditionExpression = "PayerAccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<PaymentTransactionDb> transactionDbs = DbCRUD<PaymentTransactionDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(transactionDbs))
                    {
                        await foreach (PaymentTransactionDb transactionDb in transactionDbs)
                        {                      
                            if((EntryType.StringToType(transactionDb.EntryType) == EntryType.Type.Debit) || 
                                (EntryType.StringToType(transactionDb.EntryType) == EntryType.Type.Withdraw))
                            {
                                BankActivity activity = new BankActivity()
                                {
                                    AccountID = accountID,
                                    Amount = transactionDb.TotalAmount,
                                    Description = transactionDb.Notes,
                                    PostDate = transactionDb.CreateDate,
                                    TransactionID = transactionDb.TransactionID,
                                    Year = transactionDb.Year,
                                    YearMonth = transactionDb.YearMonth,
                                    TransactionType = TransactionType.TypeToFriendlyString(TransactionType.StringToType(transactionDb.TransactionType)),
                                    TransferType = EntryType.TypeToFriendlyString(EntryType.StringToType(transactionDb.EntryType))
                                };

                                bankActivities.Add(activity);
                            }
                        }

                        if (yearOnly)
                        {
                            bankActivities = bankActivities.FindAll(item => FormatValue.IsEqual(item.Year, duration));
                        }
                        else
                        {
                            if (FormatValue.NotEmptyValue(duration))
                            {
                                bankActivities = bankActivities.FindAll(item => FormatValue.IsEqual(item.YearMonth, duration));
                            }
                            else
                            {
                                // return all
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("JournalOperation::GetBankDebitActivitiesAsync", ex, context);
                throw;
            }

            return bankActivities;
        }

        public static async Task<List<BankActivity>> GetBankCreditActivitiesAsync(string accountID, long year, long month, ILambdaContext context)
        {
            List<BankActivity> bankActivities = new List<BankActivity>();
            try
            {
                if (year > 0)
                {
                    if (year > DateTime.Now.Year)
                    {
                        throw ResponseStatusFactory.BadRequest("Invalid year specified.");
                    }
                }

                if (month > 0)
                {
                    if (month > 12)
                    {
                        throw ResponseStatusFactory.BadRequest("Invalid month specified.");
                    }
                }

                bool yearOnly = false;
                string duration = "";
                if ((year == 0) && (month == 0))
                {
                    // use current month - none specified
                    duration = "";
                }
                else if ((year > 0) && (month == 0))
                {
                    // use current month - year specified
                    DateTime date = new DateTime((int)year, 1, 1);
                    duration = FormatValue.GetYear(date);
                    yearOnly = true;
                }
                else if ((year > 0) && (month > 0))
                {
                    // use current month - year and month specified
                    DateTime date = new DateTime((int)year, (int)month, 1);
                    duration = FormatValue.GetYearMonth(date);
                }
                else
                {
                    // use current month - year and month specified
                    DateTime date = new DateTime(DateTime.Now.Year, (int)month, 1);
                    duration = FormatValue.GetYearMonth(date);
                }

                if (FormatValue.NotEmptyValue(accountID))
                {
                    var attrValues = new Dictionary<string, AttributeValue>()
                    {
                        { ":v_AccountID", new AttributeValue(accountID)},
                    };

                    QueryRequest request = new QueryRequest()
                    {
                        TableName = "PaymentTransaction",
                        IndexName = "PayeeAccountID-index",
                        KeyConditionExpression = "PayeeAccountID = :v_AccountID",
                        ExpressionAttributeValues = attrValues
                    };

                    IAsyncEnumerable<PaymentTransactionDb> transactionDbs = DbCRUD<PaymentTransactionDb>.QueryAsync(request, context);
                    if (FormatValue.NotNull(transactionDbs))
                    {
                        await foreach (PaymentTransactionDb transactionDb in transactionDbs)
                        {
                            if ((EntryType.StringToType(transactionDb.EntryType) == EntryType.Type.Credit) 
                                || (EntryType.StringToType(transactionDb.EntryType) == EntryType.Type.Deposit)
                                || (EntryType.StringToType(transactionDb.EntryType) == EntryType.Type.Charge))
                            {
                                BankActivity activity = new BankActivity()
                                {
                                    AccountID = accountID,
                                    Amount = transactionDb.TotalAmount,
                                    Description = transactionDb.Notes,
                                    PostDate = transactionDb.CreateDate,
                                    TransactionID = transactionDb.TransactionID,
                                    Year = transactionDb.Year,
                                    YearMonth = transactionDb.YearMonth,
                                    TransactionType = TransactionType.TypeToFriendlyString(TransactionType.StringToType(transactionDb.TransactionType)),
                                    TransferType = EntryType.TypeToFriendlyString(EntryType.StringToType(transactionDb.EntryType))
                                };

                                bankActivities.Add(activity);
                            }
                        }

                        if (yearOnly)
                        {
                            bankActivities = bankActivities.FindAll(item => FormatValue.IsEqual(item.Year, duration));
                        }
                        else
                        {
                            if (FormatValue.NotEmptyValue(duration))
                            {
                                bankActivities = bankActivities.FindAll(item => FormatValue.IsEqual(item.YearMonth, duration));
                            }
                            else
                            {
                                // return all
                            }
                        }
                    }
                }
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("JournalOperation::GetBankCreditActivitiesAsync", ex, context);
                throw;
            }

            return bankActivities;
        }

        public static async Task<List<BankActivity>> GetBankActivitiesAsync(string accountID, long year, long month, ILambdaContext context)
        {
            List<BankActivity> bankActivities = new List<BankActivity>();
            try
            {
                List<BankActivity> bankCreditActivities = await GetBankCreditActivitiesAsync(accountID, year, month, context);
                List<BankActivity> bankDebitActivities = await GetBankDebitActivitiesAsync(accountID, year, month, context);

                bankActivities.AddRange(bankCreditActivities);
                bankActivities.AddRange(bankDebitActivities);
            }
            catch (Exception ex) when (ex is not ResponseStatusException)
            {
                Logger.Error("JournalOperation::GetBankCreditActivitiesAsync", ex, context);
                throw;
            }

            return bankActivities;
        }
    }
}
