using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScanPay.DataModel.Model
{
    public static class EventFundraiserQuestionFlows
    {
        private static readonly Dictionary<
            string,
            EventFundraiserQuestionFlow> _flows =
            new()
            {
            {
                EventFundraiserTypes.GolfTournament,
                BuildGolfFlow()
            },

            {
                EventFundraiserTypes.Gala,
                BuildGalaFlow()
            },

            {
                EventFundraiserTypes.BenefitDinner,
                BuildDinnerFlow()
            },

            {
                EventFundraiserTypes.Workshop,
                BuildWorkshopFlow()
            },

            {
                EventFundraiserTypes.Seminar,
                BuildWorkshopFlow()
            },

            {
                EventFundraiserTypes.DanceRecital,
                BuildDanceRecitalFlow()
            }
            };

        public static EventFundraiserQuestionFlow
            Get(string type)
        {
            return _flows.TryGetValue(
                type,
                out var flow)
                ? flow
                : BuildDefaultFlow();
        }

        #region Golf Tournament

        private static EventFundraiserQuestionFlow
            BuildGolfFlow()
        {
            return new EventFundraiserQuestionFlow
            {
                EventFundraiserType =
                    EventFundraiserTypes.GolfTournament,

                Questions =
                [
                    new Question
                {
                    ParameterName =
                        "registration_type",

                    Statement =
                        "Will golfers register as singles, twosomes, or foursomes?",

                    Required = true,

                    PredefinedValues =
                    [
                        "single",
                        "twosome",
                        "foursome"
                    ]
                },

                new Question
                {
                    ParameterName =
                        "player_count",

                    Statement =
                        "About how many golfers are you expecting?",

                    Required = true
                },

                new Question
                {
                    ParameterName =
                        "includes_dinner",

                    Statement =
                        "Will there be dinner or awards afterward?",

                    Required = true,

                    PredefinedValues =
                    [
                        "yes",
                        "no"
                    ]
                },

                new Question
                {
                    ParameterName =
                        "contest_types",

                    Statement =
                        "Would you like contests such as longest drive or closest to the pin?",

                    PredefinedValues =
                    [
                        "longest_drive",
                        "closest_to_pin",
                        "hole_in_one",
                        "putting_contest"
                    ]
                },

                new Question
                {
                    ParameterName =
                        "sponsorship_enabled",

                    Statement =
                        "Would you like sponsorship packages?",

                    Required = true,

                    PredefinedValues =
                    [
                        "yes",
                        "no"
                    ]
                }
                ],

                RecommendedRevenueStreams =
                [
                    "Single Golfer Registration",
                "Twosome Registration",
                "Foursome Registration",
                "Hole Sponsor",
                "Title Sponsor",
                "Dinner Sponsor",
                "Mulligan Packages",
                "Raffle",
                "Silent Auction"
                ],

                SuggestedSponsors =
                [
                    "Title Sponsor",
                "Hole Sponsor",
                "Golf Cart Sponsor",
                "Lunch Sponsor",
                "Dinner Sponsor",
                "Beverage Cart Sponsor",
                "Contest Sponsor"
                ]
            };
        }

        #endregion

        #region Gala

        private static EventFundraiserQuestionFlow
            BuildGalaFlow()
        {
            return new EventFundraiserQuestionFlow
            {
                EventFundraiserType =
                    EventFundraiserTypes.Gala,

                Questions =
                [
                    new Question
                {
                    ParameterName =
                        "ticket_model",

                    Statement =
                        "Will guests purchase individual tickets, tables, or both?",

                    Required = true,

                    PredefinedValues =
                    [
                        "individual",
                        "tables",
                        "both"
                    ]
                },

                new Question
                {
                    ParameterName =
                        "table_size",

                    Statement =
                        "What table size would you like to offer?",

                    Required = true,

                    PredefinedValues =
                    [
                        "8",
                        "10",
                        "12"
                    ]
                },

                new Question
                {
                    ParameterName =
                        "auction_enabled",

                    Statement =
                        "Would you like to include a silent or live auction?",

                    Required = true,

                    PredefinedValues =
                    [
                        "silent",
                        "live",
                        "both",
                        "none"
                    ]
                },

                new Question
                {
                    ParameterName =
                        "fund_a_need",

                    Statement =
                        "Would you like a fund-a-need / paddle raise moment during the gala?",

                    PredefinedValues =
                    [
                        "yes",
                        "no"
                    ]
                }
                ],

                RecommendedRevenueStreams =
                [
                    "Individual Tickets",
                "VIP Tickets",
                "Table Sales",
                "Corporate Sponsorships",
                "Silent Auction",
                "Live Auction",
                "Fund-A-Need",
                "Wine Pull",
                "Raffle"
                ],

                SuggestedSponsors =
                [
                    "Title Sponsor",
                "Presenting Sponsor",
                "Dinner Sponsor",
                "Wine Sponsor",
                "Entertainment Sponsor",
                "Table Sponsor",
                "Auction Sponsor"
                ]
            };
        }

        #endregion

        #region Benefit Dinner

        private static EventFundraiserQuestionFlow
            BuildDinnerFlow()
        {
            return new EventFundraiserQuestionFlow
            {
                EventFundraiserType =
                    EventFundraiserTypes.BenefitDinner,

                Questions =
                [
                    new Question
                {
                    ParameterName =
                        "ticket_type",

                    Statement =
                        "Will attendees purchase individual tickets or reserved tables?",

                    Required = true,

                    PredefinedValues =
                    [
                        "individual",
                        "tables",
                        "both"
                    ]
                },

                new Question
                {
                    ParameterName =
                        "meal_style",

                    Statement =
                        "Will this be buffet, plated dinner, or cocktail reception?",

                    Required = true,

                    PredefinedValues =
                    [
                        "buffet",
                        "plated",
                        "cocktail"
                    ]
                },

                new Question
                {
                    ParameterName =
                        "table_size",

                    Statement =
                        "What table size would you like?",

                    PredefinedValues =
                    [
                        "8",
                        "10",
                        "12"
                    ]
                }
                ],

                RecommendedRevenueStreams =
                [
                    "Dinner Tickets",
                "VIP Tables",
                "Sponsor Tables",
                "Dessert Auction",
                "Raffle",
                "Live Appeal"
                ],

                SuggestedSponsors =
                [
                    "Dinner Sponsor",
                "Venue Sponsor",
                "Entertainment Sponsor",
                "Dessert Sponsor"
                ]
            };
        }

        #endregion

        #region Workshop

        private static EventFundraiserQuestionFlow
            BuildWorkshopFlow()
        {
            return new EventFundraiserQuestionFlow
            {
                EventFundraiserType =
                    EventFundraiserTypes.Workshop,

                Questions =
                [
                    new Question
                    {
                        ParameterName =
                            "ticket_types",

                        Statement =
                            "What ticket or registration types should we offer, such as general admission, VIP, student, family, or free registration?",

                        Required = true
                    },

                    new Question
                    {
                        ParameterName =
                            "capacity",

                        Statement =
                            "How many attendees can the workshop support?",

                        Required = true
                    },

                    new Question
                    {
                        ParameterName =
                            "instructor_type",

                        Statement =
                            "Who will lead the workshop — staff, volunteer expert, guest speaker, or partner organization?"
                    },

                    new Question
                    {
                        ParameterName =
                            "venue_type",

                        Statement =
                            "Will the workshop be online, in person, or hybrid?",

                        PredefinedValues =
                        [
                            "online",
                            "in_person",
                            "hybrid"
                        ]
                    }
                ],

                RecommendedRevenueStreams =
                [
                    "General Registration",
                    "VIP Registration",
                    "Student Tickets",
                    "Family Passes",
                    "Suggested Donations",
                    "Sponsor Underwriting"
                ],

                SuggestedSponsors =
                [
                    "Workshop Sponsor",
                    "Materials Sponsor",
                    "Community Partner",
                    "Scholarship Sponsor"
                ]
            };
        }

        #endregion

        #region Dance Recital

        private static EventFundraiserQuestionFlow
            BuildDanceRecitalFlow()
        {
            return new EventFundraiserQuestionFlow
            {
                EventFundraiserType =
                    EventFundraiserTypes.DanceRecital,

                Questions =
                [
                    new Question
                    {
                        ParameterName =
                            "ticket_types",

                        Statement =
                            "What ticket types should we offer, such as adult, student, senior, VIP, family pass, or reserved seating?",

                        Required = true
                    },

                    new Question
                    {
                        ParameterName =
                            "seating_model",

                        Statement =
                            "Will seating be general admission, reserved seating, or both?",

                        Required = true,

                        PredefinedValues =
                        [
                            "general_admission",
                            "reserved",
                            "both"
                        ]
                    },

                    new Question
                    {
                        ParameterName =
                            "performer_count",

                        Statement =
                            "About how many dancers or performers will participate?"
                    },

                    new Question
                    {
                        ParameterName =
                            "show_count",

                        Statement =
                            "Will there be one performance or multiple showtimes?"
                    }
                ],

                RecommendedRevenueStreams =
                [
                    "Adult Tickets",
                    "Student Tickets",
                    "Senior Tickets",
                    "VIP Seating",
                    "Family Passes",
                    "Program Ads",
                    "Flower Sales",
                    "Video Packages"
                ],

                SuggestedSponsors =
                [
                    "Presenting Sponsor",
                    "Program Sponsor",
                    "Costume Sponsor",
                    "Flower Sponsor",
                    "Video Sponsor"
                ]
            };
        }

        #endregion

        #region Default

        private static EventFundraiserQuestionFlow
            BuildDefaultFlow()
        {
            return new EventFundraiserQuestionFlow
            {
                EventFundraiserType =
                    EventFundraiserTypes.Unknown,

                Questions =
                [
                    new Question
                {
                    ParameterName =
                        "event_type",

                    Statement =
                        "What type of fundraising event would you like to create?"
                },

                new Question
                {
                    ParameterName =
                        "audience",

                    Statement =
                        "Who is your expected audience?"
                }
                ],

                RecommendedRevenueStreams =
                [
                    "Ticket Sales",
                "Donations",
                "Sponsors"
                ],

                SuggestedSponsors =
                [
                    "Local Businesses",
                "Community Sponsors"
                ]
            };
        }

        #endregion
    }
}
