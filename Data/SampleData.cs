using System;
using System.Collections.Generic;
using System.Linq;
using AgriYard.Models;

namespace AgriYard.Data
{
    /// <summary>
    /// Thread-safe in-memory data store for the AgriYard application.
    /// Contains realistic demonstration data matching the exact numbers and text in the Figma design PDF.
    /// Notice: This class serves data purely from memory; no database connection is required or used.
    /// </summary>
    public static class SampleData
    {
        private static readonly object _lock = new object();

        // --------------------------------------------------------------------
        // STATIC COLLECTIONS & DYNAMIC DATABASE-BACKED SETTINGS
        // --------------------------------------------------------------------
        private static string _helplineNumber = "+91 8238930700";
        private static string _supportEmail = "support@agriyard.com";
        private static string _appVersion = "v1.0.0";
        private static string _adminPassword = "H@rsh@l12";

        public static string HelplineNumber
        {
            get { return DbHelper.GetSetting("SupportHelpline", _helplineNumber); }
            set { _helplineNumber = value; DbHelper.SaveSetting("SupportHelpline", value); }
        }
        public static string SupportEmail
        {
            get { return DbHelper.GetSetting("SupportEmail", _supportEmail); }
            set { _supportEmail = value; DbHelper.SaveSetting("SupportEmail", value); }
        }
        public static string AppVersion
        {
            get { return DbHelper.GetSetting("AppVersion", _appVersion); }
            set { _appVersion = value; DbHelper.SaveSetting("AppVersion", value); }
        }
        public static string AdminPassword
        {
            get { return DbHelper.GetSetting("AdminPassword", _adminPassword); }
            set { _adminPassword = value; DbHelper.SaveSetting("AdminPassword", value); }
        }

        public static UserModel CurrentUser { get; set; }
        public static string DefaultYard { get; set; }

        private static List<YardModel> _yards;
        private static List<CropModel> _crops;
        private static List<MarketRateModel> _marketRates;
        private static List<MarketRateModel> _gainers;
        private static List<MarketRateModel> _losers;
        private static List<PriceHistoryModel> _wheatHistory;
        private static List<ShopModel> _shops;
        private static List<UserModel> _users;
        private static List<AlertModel> _alerts;

        static SampleData()
        {
            DefaultYard = "Rajkot Marketing Yard";
            CurrentUser = DbHelper.GetUserById(1) ?? new UserModel(1, "Harshal Dobariya", "harshal.dobariya@example.com", "8238930700", "Farmer", "Active", "Junagadh, Gujarat");
            InitializeData();
        }

        /// <summary>
        /// Populates initial demonstration datasets.
        /// </summary>
        private static void InitializeData()
        {
            // 1. APMC Marketing Yards (Pages 4, 7, 8)
            _yards = new List<YardModel>
            {
                new YardModel("rajkot", "Rajkot Marketing Yard", "Rajkot", "Rajkot, Gujarat",
                    "150ft Ring Road, Rajkot, Gujarat 360005", "0281 2456789", "22+ Shops", 22, 1985,
                    "/Images/yard_rajkot.jpg"),

                new YardModel("junagadh", "Junagadh Marketing Yard", "Junagadh", "Junagadh, Gujarat",
                    "Dolatpara, Junagadh, Gujarat 362001", "0285 2631555", "22+ Shops", 22, 1982,
                    "/Images/yard_junagadh.jpg"),

                new YardModel("gondal", "Gondal Marketing Yard", "Gondal", "Gondal, Gujarat",
                    "National Highway 27, Gondal, Gujarat 360311", "0282 5220015", "22+ Shops", 22, 1978,
                    "/Images/yard_gondal.jpg"),

                new YardModel("mendarda", "Mendarda Marketing Yard", "Mendarda", "Junagadh, Gujarat",
                    "Market Yard Road, Mendarda, Gujarat 362260", "0287 2241230", "22+ Shops", 22, 1994,
                    "/Images/yard_mendarda.jpg"),

                new YardModel("jetpur", "Jetpur Marketing Yard", "Jetpur", "Rajkot, Gujarat",
                    "Station Road, Jetpur, Gujarat 360370", "0282 3220140", "22+ Shops", 22, 1988,
                    "/Images/yard_jetpur.jpg"),

                new YardModel("morbi", "Morbi Marketing Yard", "Morbi", "Morbi, Gujarat",
                    "Sanala Road, Morbi, Gujarat 363641", "0282 2230450", "22+ Shops", 22, 1986,
                    "/Images/yard_morbi.jpg")
            };

            // 2. Agricultural Crops
            _crops = new List<CropModel>
            {
                new CropModel("wheat", "Wheat", "Ghau", "Grains", "wheat"),
                new CropModel("soyabean", "Soyabean", "Soyabean", "Oilseeds", "soyabean"),
                new CropModel("chana", "Chana", "Chana", "Pulses", "chana"),
                new CropModel("cotton", "Cotton", "Kapas", "Cash Crop", "cotton"),
                new CropModel("tuver", "Tuver", "Tuver Dal", "Pulses", "tuver"),
                new CropModel("garlic", "Garlic", "Lasan", "Spices", "garlic"),
                new CropModel("groundnut", "Groundnut", "Magfali", "Oilseeds", "groundnut"),
                new CropModel("cumin", "Cumin", "Jeeru", "Spices", "cumin")
            };

            // 3. Today's Market Rates for 21 May 2025 (Page 9 of PDF)
            _marketRates = new List<MarketRateModel>
            {
                new MarketRateModel
                {
                    CropId = "wheat",
                    CropDisplayName = "Wheat",
                    YardId = "rajkot",
                    YardName = "Rajkot Marketing Yard",
                    ArrivalBags = 980,
                    TotalQuantityKg = 19600,
                    MinPrice = 620,
                    AvgPrice = 670,
                    MaxPrice = 720,
                    PriceChange = 60,
                    PercentageChange = 9.84m,
                    Direction = "Rise"
                },
                new MarketRateModel
                {
                    CropId = "soyabean",
                    CropDisplayName = "Soyabean",
                    YardId = "rajkot",
                    YardName = "Rajkot Marketing Yard",
                    ArrivalBags = 860,
                    TotalQuantityKg = 17200,
                    MinPrice = 600,
                    AvgPrice = 650,
                    MaxPrice = 700,
                    PriceChange = 80,
                    PercentageChange = 14.04m,
                    Direction = "Rise"
                },
                new MarketRateModel
                {
                    CropId = "chana",
                    CropDisplayName = "Chana",
                    YardId = "rajkot",
                    YardName = "Rajkot Marketing Yard",
                    ArrivalBags = 750,
                    TotalQuantityKg = 15000,
                    MinPrice = 540,
                    AvgPrice = 590,
                    MaxPrice = 640,
                    PriceChange = -90,
                    PercentageChange = -14.29m,
                    Direction = "Fall"
                },
                new MarketRateModel
                {
                    CropId = "cotton",
                    CropDisplayName = "Cotton",
                    YardId = "rajkot",
                    YardName = "Rajkot Marketing Yard",
                    ArrivalBags = 1020,
                    TotalQuantityKg = 20400,
                    MinPrice = 740,
                    AvgPrice = 810,
                    MaxPrice = 880,
                    PriceChange = 120,
                    PercentageChange = 17.39m,
                    Direction = "Rise"
                },
                new MarketRateModel
                {
                    CropId = "tuver",
                    CropDisplayName = "Tuver",
                    YardId = "rajkot",
                    YardName = "Rajkot Marketing Yard",
                    ArrivalBags = 680,
                    TotalQuantityKg = 13600,
                    MinPrice = 700,
                    AvgPrice = 760,
                    MaxPrice = 820,
                    PriceChange = 50,
                    PercentageChange = 7.25m,
                    Direction = "Rise"
                },
                new MarketRateModel
                {
                    CropId = "garlic",
                    CropDisplayName = "Garlic",
                    YardId = "rajkot",
                    YardName = "Rajkot Marketing Yard",
                    ArrivalBags = 560,
                    TotalQuantityKg = 11200,
                    MinPrice = 900,
                    AvgPrice = 1020,
                    MaxPrice = 1140,
                    PriceChange = 60,
                    PercentageChange = 6.32m,
                    Direction = "Rise"
                },
                // Jetpur Marketing Yard Crops & Rates
                new MarketRateModel { CropId = "wheat", CropDisplayName = "Wheat", YardId = "jetpur", YardName = "Jetpur Marketing Yard", ArrivalBags = 860, TotalQuantityKg = 17200, MinPrice = 610, AvgPrice = 665, MaxPrice = 715, PriceChange = 45, PercentageChange = 7.25m, Direction = "Rise" },
                new MarketRateModel { CropId = "soyabean", CropDisplayName = "Soyabean", YardId = "jetpur", YardName = "Jetpur Marketing Yard", ArrivalBags = 680, TotalQuantityKg = 13600, MinPrice = 590, AvgPrice = 640, MaxPrice = 690, PriceChange = 30, PercentageChange = 4.91m, Direction = "Rise" },
                new MarketRateModel { CropId = "chana", CropDisplayName = "Chana", YardId = "jetpur", YardName = "Jetpur Marketing Yard", ArrivalBags = 580, TotalQuantityKg = 11600, MinPrice = 530, AvgPrice = 580, MaxPrice = 630, PriceChange = -20, PercentageChange = -3.33m, Direction = "Fall" },
                new MarketRateModel { CropId = "cotton", CropDisplayName = "Cotton", YardId = "jetpur", YardName = "Jetpur Marketing Yard", ArrivalBags = 920, TotalQuantityKg = 18400, MinPrice = 750, AvgPrice = 820, MaxPrice = 890, PriceChange = 80, PercentageChange = 10.81m, Direction = "Rise" },
                new MarketRateModel { CropId = "tuver", CropDisplayName = "Tuver", YardId = "jetpur", YardName = "Jetpur Marketing Yard", ArrivalBags = 520, TotalQuantityKg = 10400, MinPrice = 710, AvgPrice = 770, MaxPrice = 830, PriceChange = 40, PercentageChange = 5.48m, Direction = "Rise" },
                new MarketRateModel { CropId = "garlic", CropDisplayName = "Garlic", YardId = "jetpur", YardName = "Jetpur Marketing Yard", ArrivalBags = 460, TotalQuantityKg = 9200, MinPrice = 920, AvgPrice = 1010, MaxPrice = 1100, PriceChange = 50, PercentageChange = 5.21m, Direction = "Rise" },
                new MarketRateModel { CropId = "groundnut", CropDisplayName = "Groundnut", YardId = "jetpur", YardName = "Jetpur Marketing Yard", ArrivalBags = 1150, TotalQuantityKg = 23000, MinPrice = 1150, AvgPrice = 1280, MaxPrice = 1390, PriceChange = 90, PercentageChange = 7.56m, Direction = "Rise" },
                new MarketRateModel { CropId = "cumin", CropDisplayName = "Cumin", YardId = "jetpur", YardName = "Jetpur Marketing Yard", ArrivalBags = 380, TotalQuantityKg = 7600, MinPrice = 2450, AvgPrice = 2680, MaxPrice = 2900, PriceChange = 70, PercentageChange = 2.68m, Direction = "Rise" },

                // Morbi Marketing Yard Crops & Rates
                new MarketRateModel { CropId = "wheat", CropDisplayName = "Wheat", YardId = "morbi", YardName = "Morbi Marketing Yard", ArrivalBags = 810, TotalQuantityKg = 16200, MinPrice = 605, AvgPrice = 660, MaxPrice = 710, PriceChange = 35, PercentageChange = 5.60m, Direction = "Rise" },
                new MarketRateModel { CropId = "soyabean", CropDisplayName = "Soyabean", YardId = "morbi", YardName = "Morbi Marketing Yard", ArrivalBags = 640, TotalQuantityKg = 12800, MinPrice = 600, AvgPrice = 650, MaxPrice = 700, PriceChange = 40, PercentageChange = 6.56m, Direction = "Rise" },
                new MarketRateModel { CropId = "chana", CropDisplayName = "Chana", YardId = "morbi", YardName = "Morbi Marketing Yard", ArrivalBags = 540, TotalQuantityKg = 10800, MinPrice = 535, AvgPrice = 585, MaxPrice = 635, PriceChange = -15, PercentageChange = -2.50m, Direction = "Fall" },
                new MarketRateModel { CropId = "cotton", CropDisplayName = "Cotton", YardId = "morbi", YardName = "Morbi Marketing Yard", ArrivalBags = 980, TotalQuantityKg = 19600, MinPrice = 760, AvgPrice = 830, MaxPrice = 900, PriceChange = 90, PercentageChange = 12.16m, Direction = "Rise" },
                new MarketRateModel { CropId = "tuver", CropDisplayName = "Tuver", YardId = "morbi", YardName = "Morbi Marketing Yard", ArrivalBags = 490, TotalQuantityKg = 9800, MinPrice = 715, AvgPrice = 775, MaxPrice = 835, PriceChange = 40, PercentageChange = 5.44m, Direction = "Rise" },
                new MarketRateModel { CropId = "garlic", CropDisplayName = "Garlic", YardId = "morbi", YardName = "Morbi Marketing Yard", ArrivalBags = 390, TotalQuantityKg = 7800, MinPrice = 940, AvgPrice = 1030, MaxPrice = 1120, PriceChange = 60, PercentageChange = 6.19m, Direction = "Rise" },
                new MarketRateModel { CropId = "groundnut", CropDisplayName = "Groundnut", YardId = "morbi", YardName = "Morbi Marketing Yard", ArrivalBags = 1020, TotalQuantityKg = 20400, MinPrice = 1140, AvgPrice = 1270, MaxPrice = 1380, PriceChange = 80, PercentageChange = 6.72m, Direction = "Rise" },
                new MarketRateModel { CropId = "cumin", CropDisplayName = "Cumin", YardId = "morbi", YardName = "Morbi Marketing Yard", ArrivalBags = 480, TotalQuantityKg = 9600, MinPrice = 2400, AvgPrice = 2650, MaxPrice = 2880, PriceChange = 110, PercentageChange = 4.33m, Direction = "Rise" }
            };

            // 4. Price Rise / Top Gainers (Page 12 of PDF)
            _gainers = new List<MarketRateModel>
            {
                new MarketRateModel { CropDisplayName = "Cotton", AvgPrice = 810, PriceChange = 120, PercentageChange = 17.39m, CropId = "cotton" },
                new MarketRateModel { CropDisplayName = "Soyabean", AvgPrice = 650, PriceChange = 80,  PercentageChange = 14.04m, CropId = "soyabean" },
                new MarketRateModel { CropDisplayName = "Wheat",   AvgPrice = 670, PriceChange = 60,  PercentageChange = 9.84m,  CropId = "wheat" },
                new MarketRateModel { CropDisplayName = "Tuver",   AvgPrice = 760, PriceChange = 50,  PercentageChange = 7.25m,  CropId = "tuver" },
                new MarketRateModel { CropDisplayName = "Garlic",  AvgPrice = 1020, PriceChange = 60, PercentageChange = 6.32m,  CropId = "garlic" }
            };

            // 5. Price Fall / Top Losers (Page 13 of PDF)
            _losers = new List<MarketRateModel>
            {
                new MarketRateModel { CropDisplayName = "Chana",    AvgPrice = 540,  PriceChange = -90, PercentageChange = -14.29m, CropId = "chana" },
                new MarketRateModel { CropDisplayName = "Tuver",    AvgPrice = 670,  PriceChange = -80, PercentageChange = -10.67m, CropId = "tuver" },
                new MarketRateModel { CropDisplayName = "Soyabean", AvgPrice = 600,  PriceChange = -60, PercentageChange = -9.09m,  CropId = "soyabean" },
                new MarketRateModel { CropDisplayName = "Wheat",    AvgPrice = 600,  PriceChange = -40, PercentageChange = -6.25m,  CropId = "wheat" },
                new MarketRateModel { CropDisplayName = "Garlic",   AvgPrice = 1010, PriceChange = -40, PercentageChange = -3.81m,  CropId = "garlic" }
            };

            // 6. 7-Day History for Wheat (Ghau) (Pages 10, 11 of PDF)
            DateTime histToday = DateTime.Today;
            _wheatHistory = new List<PriceHistoryModel>
            {
                new PriceHistoryModel(histToday.ToString("dd MMM yyyy"), histToday.ToString("dd MMM"), 620, 670, 720, 950),
                new PriceHistoryModel(histToday.AddDays(-1).ToString("dd MMM yyyy"), histToday.AddDays(-1).ToString("dd MMM"), 610, 660, 710, 920),
                new PriceHistoryModel(histToday.AddDays(-2).ToString("dd MMM yyyy"), histToday.AddDays(-2).ToString("dd MMM"), 625, 675, 725, 890),
                new PriceHistoryModel(histToday.AddDays(-3).ToString("dd MMM yyyy"), histToday.AddDays(-3).ToString("dd MMM"), 600, 650, 700, 910),
                new PriceHistoryModel(histToday.AddDays(-4).ToString("dd MMM yyyy"), histToday.AddDays(-4).ToString("dd MMM"), 615, 665, 715, 870),
                new PriceHistoryModel(histToday.AddDays(-5).ToString("dd MMM yyyy"), histToday.AddDays(-5).ToString("dd MMM"), 630, 680, 730, 840),
                new PriceHistoryModel(histToday.AddDays(-6).ToString("dd MMM yyyy"), histToday.AddDays(-6).ToString("dd MMM"), 590, 640, 690, 800)
            };

            // 7. Trusted Shop Directory (Page 14 of PDF)
_shops = new List<ShopModel>
            {
                new ShopModel(1, "Patel Corporation", "+91 98765 43211", "Rajkot Marketing Yard", "Bharatbhai Patel", "1"),
                new ShopModel(2, "Shree Krishna Traders", "+91 98765 43213", "Rajkot Marketing Yard", "Kishorbhai Radadiya", "2"),
                new ShopModel(3, "Balaji Trading Co.", "+91 98765 43215", "Rajkot Marketing Yard", "Sanjaybhai Balaji", "3"),
                new ShopModel(4, "Shakti Commission Agent", "+91 98765 43218", "Rajkot Marketing Yard", "Shaktisinh Jadeja", "4"),
                new ShopModel(5, "Radhe Shyam Agro", "+91 98240 11234", "Rajkot Marketing Yard", "Kiritbhai Thummar", "5"),
                new ShopModel(6, "Khedut Bandhu Trading", "+91 98240 22345", "Rajkot Marketing Yard", "Mansukhbhai Dobariya", "6"),
                new ShopModel(7, "Ambika Grain Merchant", "+91 98240 33456", "Rajkot Marketing Yard", "Gordhanbhai Savaliya", "7"),
                new ShopModel(8, "Jay Ambe Agro Agencies", "+91 98240 44567", "Rajkot Marketing Yard", "Hasmukhbhai Vekariya", "8"),
                new ShopModel(9, "Saurashtra Commodity Traders", "+91 98240 55678", "Rajkot Marketing Yard", "Dipakbhai Gajera", "9"),
                new ShopModel(10, "Maruti Nandan Traders", "+91 98240 66789", "Rajkot Marketing Yard", "Ashokbhai Sorathiya", "10"),
                new ShopModel(11, "Chamunda Cotton Agency", "+91 98240 77890", "Rajkot Marketing Yard", "Rajubhai Dhaduk", "11"),
                new ShopModel(12, "Navrang Agro Commodities", "+91 98240 88901", "Rajkot Marketing Yard", "Jentibhai Bhalala", "12"),
                new ShopModel(13, "Mahavir Grain Trading", "+91 98240 99012", "Rajkot Marketing Yard", "Pravinbhai Shah", "13"),
                new ShopModel(14, "Hari Om Agri Business", "+91 98241 12345", "Rajkot Marketing Yard", "Dhirubhai Mendapara", "14"),
                new ShopModel(15, "Shreeji Crop Care & Trading", "+91 98241 23456", "Rajkot Marketing Yard", "Vallabhbhai Boghra", "15"),
                new ShopModel(16, "Gujarat Agro Seeds", "+91 98241 34567", "Rajkot Marketing Yard", "Pareshbhai Hirpara", "16"),
                new ShopModel(17, "Kailash Agro Products", "+91 98241 45678", "Rajkot Marketing Yard", "Arvindbhai Ramani", "17"),
                new ShopModel(18, "Vrundavan Grain Broker", "+91 98241 56789", "Rajkot Marketing Yard", "Bipinbhai Kaswala", "18"),
                new ShopModel(19, "Tirupati Oil & Agro Agency", "+91 98241 67890", "Rajkot Marketing Yard", "Mukeshbhai Donda", "19"),
                new ShopModel(20, "Sarvoday Khedut Traders", "+91 98241 78901", "Rajkot Marketing Yard", "Chandubhai Pansuriya", "20"),
                new ShopModel(21, "Gopi Agro Trading Co.", "+91 98241 89012", "Rajkot Marketing Yard", "Vipulbhai Sutariya", "21"),
                new ShopModel(22, "Kishan Mitra Commission", "+91 98241 90123", "Rajkot Marketing Yard", "Hareshbhai Kakadiya", "22"),
                new ShopModel(23, "Mahadev Agency", "+91 98251 12345", "Junagadh Marketing Yard", "Govindbhai Dabhi", "1"),
                new ShopModel(24, "Girnar Agro Traders", "+91 98252 23456", "Junagadh Marketing Yard", "Nileshbhai Chudasama", "2"),
                new ShopModel(25, "Somnath Grain Merchant", "+91 98253 34567", "Junagadh Marketing Yard", "Bhaveshbhai Joshi", "3"),
                new ShopModel(26, "Dolatpara Commission Agent", "+91 98254 45678", "Junagadh Marketing Yard", "Mansukhbhai Solanki", "4"),
                new ShopModel(27, "Bhavnath Commodity Traders", "+91 98255 56789", "Junagadh Marketing Yard", "Ketanbhai Parmar", "5"),
                new ShopModel(28, "Gir Khedut Agro Trading", "+91 98256 67890", "Junagadh Marketing Yard", "Devayatbhai Mori", "6"),
                new ShopModel(29, "Damodar Seeds & Spices", "+91 98257 78901", "Junagadh Marketing Yard", "Lalitbhai Bhatt", "7"),
                new ShopModel(30, "Ashapura Agro Agency", "+91 98258 89012", "Junagadh Marketing Yard", "Maheshbhai Zala", "8"),
                new ShopModel(31, "Shree Ram Groundnut Traders", "+91 98259 90123", "Junagadh Marketing Yard", "Vasantbhai Barad", "9"),
                new ShopModel(32, "Saraswati Grain Corporation", "+91 98250 11223", "Junagadh Marketing Yard", "Hiteshbhai Rathod", "10"),
                new ShopModel(33, "Sorath Mandi Merchants", "+91 98250 22334", "Junagadh Marketing Yard", "Pravinbhai Jadeja", "11"),
                new ShopModel(34, "Kisan Seva Trading Co.", "+91 98250 33445", "Junagadh Marketing Yard", "Prabhubhai Vala", "12"),
                new ShopModel(35, "Amrut Krishi Agency", "+91 98250 44556", "Junagadh Marketing Yard", "Naranbhai Chavda", "13"),
                new ShopModel(36, "Shiv Shakti Grain Brokers", "+91 98250 55667", "Junagadh Marketing Yard", "Girishbhai Dave", "14"),
                new ShopModel(37, "Umiya Agro Commission", "+91 98250 66778", "Junagadh Marketing Yard", "Dayabhai Patel", "15"),
                new ShopModel(38, "Junagadh Khedut Bazaar", "+91 98250 77889", "Junagadh Marketing Yard", "Bhimjibhai Dabhi", "16"),
                new ShopModel(39, "Riddhi Siddhi Agri Store", "+91 98250 88990", "Junagadh Marketing Yard", "Vithalbhai Solanki", "17"),
                new ShopModel(40, "Jay Somnath Oilseeds", "+91 98250 99001", "Junagadh Marketing Yard", "Jagdishbhai Koli", "18"),
                new ShopModel(41, "Dattatreya Grain Hub", "+91 98251 22334", "Junagadh Marketing Yard", "Manilal Trivedi", "19"),
                new ShopModel(42, "Shree Maruti Mandi Co.", "+91 98251 33445", "Junagadh Marketing Yard", "Karsanbhai Vaja", "20"),
                new ShopModel(43, "Gir Ganga Crop Agency", "+91 98251 44556", "Junagadh Marketing Yard", "Dineshbhai Ahir", "21"),
                new ShopModel(44, "Junagadh Krishi Bhandar", "+91 98251 55667", "Junagadh Marketing Yard", "Rameshbhai Jadav", "22"),
                new ShopModel(45, "Jay Khodiyar Traders", "+91 98981 11222", "Gondal Marketing Yard", "Pravinbhai Khodiyar", "1"),
                new ShopModel(46, "Bapa Sitaram Trading", "+91 98982 22333", "Gondal Marketing Yard", "Gordhanbhai Bhalani", "2"),
                new ShopModel(47, "Om Agro Traders", "+91 98983 33444", "Gondal Marketing Yard", "Hasmukhbhai Om", "3"),
                new ShopModel(48, "Sardar Patel Commission", "+91 98984 44555", "Gondal Marketing Yard", "Hareshbhai Patel", "4"),
                new ShopModel(49, "Bhoomi Seeds & Spices", "+91 98985 55666", "Gondal Marketing Yard", "Dhirubhai Sojitra", "5"),
                new ShopModel(50, "Bhagvati Chilli Merchants", "+91 98986 66777", "Gondal Marketing Yard", "Mansukhbhai Radadiya", "6"),
                new ShopModel(51, "Gondal Cotton & Oil Agency", "+91 98987 77888", "Gondal Marketing Yard", "Kishorbhai Dobariya", "7"),
                new ShopModel(52, "Shree Umiya Krishi Trading", "+91 98988 88999", "Gondal Marketing Yard", "Jayantibhai Pansuriya", "8"),
                new ShopModel(53, "Naresh Trading Company", "+91 98989 99000", "Gondal Marketing Yard", "Nareshbhai Vachhani", "9"),
                new ShopModel(54, "Gondal Mandi Spice Brokers", "+91 98980 12345", "Gondal Marketing Yard", "Bhupatbhai Chovatiya", "10"),
                new ShopModel(55, "Sitaram Grain Agency", "+91 98980 23456", "Gondal Marketing Yard", "Vasantbhai Bhalala", "11"),
                new ShopModel(56, "Royal Agro Commodities", "+91 98980 34567", "Gondal Marketing Yard", "Dharmeshbhai Virani", "12"),
                new ShopModel(57, "Khedut Kalyan Agency", "+91 98980 45678", "Gondal Marketing Yard", "Rameshbhai Movaliya", "13"),
                new ShopModel(58, "Jay Jalaram Agri Centre", "+91 98980 56789", "Gondal Marketing Yard", "Kantibhai Kotadiya", "14"),
                new ShopModel(59, "Shreeji Sesame & Grain Traders", "+91 98980 67890", "Gondal Marketing Yard", "Bharatbhai Thesiya", "15"),
                new ShopModel(60, "Maruti Mandi Merchants", "+91 98980 78901", "Gondal Marketing Yard", "Girishbhai Shingala", "16"),
                new ShopModel(61, "Gondal Krishi Bazaar", "+91 98980 89012", "Gondal Marketing Yard", "Pravinbhai Lunagariya", "17"),
                new ShopModel(62, "Mahalaxmi Agro Agency", "+91 98980 90123", "Gondal Marketing Yard", "Ashokbhai Dudhat", "18"),
                new ShopModel(63, "Gajanan Commission Agent", "+91 98981 23456", "Gondal Marketing Yard", "Dilipbhai Vekariya", "19"),
                new ShopModel(64, "Parshwanath Grain Brokers", "+91 98981 34567", "Gondal Marketing Yard", "Shantilal Shah", "20"),
                new ShopModel(65, "Shree Ram Agri Link", "+91 98981 45678", "Gondal Marketing Yard", "Chetanbhai Padaliya", "21"),
                new ShopModel(66, "Swastik Mandi Traders", "+91 98981 56789", "Gondal Marketing Yard", "Sunilbhai Sakhiya", "22"),
                new ShopModel(67, "Shivam Enterprise", "+91 98242 11223", "Mendarda Marketing Yard", "Mukeshbhai Shivam", "1"),
                new ShopModel(68, "Sasangir Agro Traders", "+91 98242 22334", "Mendarda Marketing Yard", "Pravinbhai Ahir", "2"),
                new ShopModel(70, "Mendarda Khedut Seva Kendra", "+91 98242 33445", "Mendarda Marketing Yard", "Hasmukhbhai Bhalani", "3"),
                new ShopModel(71, "Gir Kesar Mango & Crop Agency", "+91 98242 44556", "Mendarda Marketing Yard", "Kishorbhai Mori", "4"),
                new ShopModel(72, "Jay Ambe Grain Store", "+91 98242 55667", "Mendarda Marketing Yard", "Nileshbhai Chudasama", "5"),
                new ShopModel(73, "Somnath Mandi Brokers", "+91 98242 66778", "Mendarda Marketing Yard", "Devayatbhai Solanki", "6"),
                new ShopModel(74, "Jay Bajarang Agro Agency", "+91 98242 77889", "Mendarda Marketing Yard", "Gordhanbhai Vala", "7"),
                new ShopModel(75, "Khodiyar Commodity Traders", "+91 98242 88990", "Mendarda Marketing Yard", "Mansukhbhai Patel", "8"),
                new ShopModel(76, "Bapa Sitaram Krishi Kendra", "+91 98242 99001", "Mendarda Marketing Yard", "Bhimjibhai Dabhi", "9"),
                new ShopModel(77, "Shree Hari Agro Business", "+91 98243 11223", "Mendarda Marketing Yard", "Lalitbhai Joshi", "10"),
                new ShopModel(78, "Radhika Seeds & Spices", "+91 98243 22334", "Mendarda Marketing Yard", "Vithalbhai Barad", "11"),
                new ShopModel(79, "Mendarda Grain Merchants", "+91 98243 33445", "Mendarda Marketing Yard", "Arvindbhai Jadeja", "12"),
                new ShopModel(69, "Ramdev Trading", "+91 82389 30700", "Mendarda Marketing Yard", "Rameshbhai Patel", "13"),
                new ShopModel(80, "Gir Ganga Agri Store", "+91 98243 44556", "Mendarda Marketing Yard", "Naranbhai Koli", "14"),
                new ShopModel(81, "Shreeji Groundnut Agency", "+91 98243 55667", "Mendarda Marketing Yard", "Vallabhbhai Savaliya", "15"),
                new ShopModel(82, "Kisan Mitra Mandi Centre", "+91 98243 66778", "Mendarda Marketing Yard", "Hareshbhai Vaja", "16"),
                new ShopModel(83, "Maruti Mandi Brokerage", "+91 98243 77889", "Mendarda Marketing Yard", "Chandubhai Rathod", "17"),
                new ShopModel(84, "Sorath Khedut Trading Co.", "+91 98243 88990", "Mendarda Marketing Yard", "Prabhubhai Ahir", "18"),
                new ShopModel(85, "Chamunda Agro Link", "+91 98243 99001", "Mendarda Marketing Yard", "Rajubhai Mori", "19"),
                new ShopModel(86, "Jay Chehar Agri Agency", "+91 98244 11223", "Mendarda Marketing Yard", "Dineshbhai Chavda", "20"),
                new ShopModel(87, "Bhavani Grain Corporation", "+91 98244 22334", "Mendarda Marketing Yard", "Karsanbhai Zala", "21"),
                new ShopModel(88, "Amrut Mandi Hub", "+91 98244 33445", "Mendarda Marketing Yard", "Girishbhai Parmar", "22"),
                new ShopModel(89, "Bhadar Valley Agro Traders", "+91 98791 11223", "Jetpur Marketing Yard", "Dhirubhai Radadiya", "1"),
                new ShopModel(90, "Jetpur Cotton Corporation", "+91 98791 22334", "Jetpur Marketing Yard", "Mansukhbhai Dobariya", "2"),
                new ShopModel(91, "Jay Sardar Grain Merchants", "+91 98791 33445", "Jetpur Marketing Yard", "Pravinbhai Savaliya", "3"),
                new ShopModel(92, "Shreeji Commodity Agency", "+91 98791 44556", "Jetpur Marketing Yard", "Kishorbhai Thummar", "4"),
                new ShopModel(93, "Bapa Sitaram Agri Broker", "+91 98791 55667", "Jetpur Marketing Yard", "Gordhanbhai Vekariya", "5"),
                new ShopModel(94, "Khodiyar Cotton Trading Co.", "+91 98791 66778", "Jetpur Marketing Yard", "Hasmukhbhai Bhalani", "6"),
                new ShopModel(95, "Radhe Agro Business", "+91 98791 77889", "Jetpur Marketing Yard", "Kiritbhai Pansuriya", "7"),
                new ShopModel(96, "Khedut Vikas Mandi Centre", "+91 98791 88990", "Jetpur Marketing Yard", "Ashokbhai Sorathiya", "8"),
                new ShopModel(97, "Jetalsar Mandi Traders", "+91 98791 99001", "Jetpur Marketing Yard", "Dipakbhai Dhaduk", "9"),
                new ShopModel(98, "Shree Krishna Oil & Seeds", "+91 98792 11223", "Jetpur Marketing Yard", "Vallabhbhai Hirpara", "10"),
                new ShopModel(99, "Ambe Agro Commission Agent", "+91 98792 22334", "Jetpur Marketing Yard", "Chandubhai Ramani", "11"),
                new ShopModel(100, "Navchetan Crop Agency", "+91 98792 33445", "Jetpur Marketing Yard", "Arvindbhai Kaswala", "12"),
                new ShopModel(101, "Mahavir Cotton & Grain Co.", "+91 98792 44556", "Jetpur Marketing Yard", "Pravinbhai Shah", "13"),
                new ShopModel(102, "Saurashtra Krishi Bhandar", "+91 98792 55667", "Jetpur Marketing Yard", "Mukeshbhai Donda", "14"),
                new ShopModel(103, "Umiya Mandi Merchants", "+91 98792 66778", "Jetpur Marketing Yard", "Jayantibhai Boghra", "15"),
                new ShopModel(104, "Maruti Nandan Agri Link", "+91 98792 77889", "Jetpur Marketing Yard", "Vipulbhai Sutariya", "16"),
                new ShopModel(105, "Swastik Grain Brokers", "+91 98792 88990", "Jetpur Marketing Yard", "Hareshbhai Kakadiya", "17"),
                new ShopModel(106, "Bhadar Mandi Trading Co.", "+91 98792 99001", "Jetpur Marketing Yard", "Bhupatbhai Chovatiya", "18"),
                new ShopModel(107, "Kishan Bandhu Agro Services", "+91 98793 11223", "Jetpur Marketing Yard", "Dharmeshbhai Virani", "19"),
                new ShopModel(108, "Gajanan Commodity Brokerage", "+91 98793 22334", "Jetpur Marketing Yard", "Rameshbhai Movaliya", "20"),
                new ShopModel(109, "Shakti Seeds & Cotton", "+91 98793 33445", "Jetpur Marketing Yard", "Shaktisinh Vala", "21"),
                new ShopModel(110, "Royal Jetpur Agro Hub", "+91 98793 44556", "Jetpur Marketing Yard", "Kantibhai Kotadiya", "22"),
                new ShopModel(111, "Machhu Kanta Agro Traders", "+91 98255 11223", "Morbi Marketing Yard", "Maganbhai Patel", "1"),
                new ShopModel(112, "Morbi Cotton & Oilseeds Co.", "+91 98255 22334", "Morbi Marketing Yard", "Chaganbhai Patel", "2"),
                new ShopModel(113, "Jay Umiya Grain Agency", "+91 98255 33445", "Morbi Marketing Yard", "Jayantilal Fultariya", "3"),
                new ShopModel(114, "Ceramic Mandi Agro Brokers", "+91 98255 44556", "Morbi Marketing Yard", "Kishorbhai Aghara", "4"),
                new ShopModel(115, "Patidar Commodity Trading", "+91 98255 55667", "Morbi Marketing Yard", "Pravinbhai Bhoraniya", "5"),
                new ShopModel(116, "Shree Ram Krishi Kendra", "+91 98255 66778", "Morbi Marketing Yard", "Gordhanbhai Kundariya", "6"),
                new ShopModel(117, "Bapa Sitaram Cotton Ginning", "+91 98255 77889", "Morbi Marketing Yard", "Mansukhbhai Kasundra", "7"),
                new ShopModel(118, "Radhe Krishna Agri Store", "+91 98255 88990", "Morbi Marketing Yard", "Hasmukhbhai Detroja", "8"),
                new ShopModel(119, "Khodiyar Mandi Commission", "+91 98255 99001", "Morbi Marketing Yard", "Dhirubhai Rangpariya", "9"),
                new ShopModel(120, "Saurashtra Sesame Agency", "+91 98256 11223", "Morbi Marketing Yard", "Ashokbhai Dalsaniya", "10"),
                new ShopModel(121, "Khedut Mitra Agro Link", "+91 98256 22334", "Morbi Marketing Yard", "Dipakbhai Jakasaniya", "11"),
                new ShopModel(122, "Navjivan Crop Services", "+91 98256 33445", "Morbi Marketing Yard", "Vallabhbhai Makasana", "12"),
                new ShopModel(123, "Shreeji Grain Merchants", "+91 98256 44556", "Morbi Marketing Yard", "Chandubhai Ughareja", "13"),
                new ShopModel(124, "Maruti Mandi Broker Co.", "+91 98256 55667", "Morbi Marketing Yard", "Arvindbhai Zalariya", "14"),
                new ShopModel(125, "Swastik Oilseeds Agency", "+91 98256 66778", "Morbi Marketing Yard", "Pravinbhai Kaila", "15"),
                new ShopModel(126, "Amrut Khedut Bazaar", "+91 98256 77889", "Morbi Marketing Yard", "Mukeshbhai Sanja", "16"),
                new ShopModel(127, "Royal Morbi Cotton Brokers", "+91 98256 88990", "Morbi Marketing Yard", "Hareshbhai Varmora", "17"),
                new ShopModel(128, "Kailash Agro Products", "+91 98256 99001", "Morbi Marketing Yard", "Bhupatbhai Sherasiya", "18"),
                new ShopModel(129, "Gajanan Mandi Hub", "+91 98257 11223", "Morbi Marketing Yard", "Dharmeshbhai Gami", "19"),
                new ShopModel(130, "Shakti Seeds & Grain Agency", "+91 98257 22334", "Morbi Marketing Yard", "Rameshbhai Godhani", "20"),
                new ShopModel(131, "Chamunda Commodity Traders", "+91 98257 33445", "Morbi Marketing Yard", "Kantibhai Halpara", "21"),
                new ShopModel(132, "Morbi Mandi Krishi Store", "+91 98257 44556", "Morbi Marketing Yard", "Sunilbhai Chadaniya", "22")
            };

            // 8. Registered App Users (Master Admin)
            _users = new List<UserModel>
            {
                new UserModel(1, "Harshal Dobariya", "hdobariya343@rku.ac.in", "+91 82389 30700", "Admin", "Active", "Junagadh, Gujarat", "H@rsh@l12")
            };

            // 9. Broadcast Alerts (Page 19 of PDF)
            _alerts = new List<AlertModel>
            {
                new AlertModel(1, "Cotton Arrival Spike at Rajkot Yard",
                    "Heavy arrival of fresh Kapas recorded this morning. Sellers advised to plan transit accordingly.",
                    "All Farmers & Traders", DateTime.Today.ToString("dd MMM yyyy"), "Active"),
                new AlertModel(2, "Monsoon APMC Holiday Notice",
                    "Marketing yards will observe market holiday on coming Monday for routine yard sanitation.",
                    "All", DateTime.Today.AddDays(-2).ToString("dd MMM yyyy"), "Active")
            };
        }

        // --------------------------------------------------------------------
        // DATA ACCESS METHODS (DATABASE FIRST WITH IN-MEMORY RESILIENCE)
        // --------------------------------------------------------------------

        public static List<YardModel> GetAllYards()
        {
            var dbList = DbHelper.GetAllYards();
            if (dbList != null && dbList.Count > 0)
            {
                lock (_lock) { _yards = dbList; }
                return dbList;
            }
            lock (_lock)
            {
                return new List<YardModel>(_yards);
            }
        }

        public static YardModel GetYardById(string id)
        {
            var dbYard = DbHelper.GetYardById(id);
            if (dbYard != null) return dbYard;
            lock (_lock)
            {
                if (string.IsNullOrEmpty(id)) return _yards.FirstOrDefault();
                var yard = _yards.FirstOrDefault(y => y.YardId.Equals(id, StringComparison.OrdinalIgnoreCase));
                return yard ?? _yards.FirstOrDefault();
            }
        }

        public static void AddYard(YardModel newYard)
        {
            DbHelper.AddYard(newYard);
            lock (_lock)
            {
                _yards.Add(newYard);
            }
        }

        public static void UpdateYard(YardModel updatedYard)
        {
            DbHelper.UpdateYard(updatedYard);
            lock (_lock)
            {
                var existing = _yards.FirstOrDefault(y =>
                    y.YardId.Equals(updatedYard.YardId, StringComparison.OrdinalIgnoreCase) ||
                    (!string.IsNullOrEmpty(updatedYard.ShortName) && y.ShortName.Equals(updatedYard.ShortName, StringComparison.OrdinalIgnoreCase)) ||
                    (!string.IsNullOrEmpty(updatedYard.YardName) && y.YardName.Equals(updatedYard.YardName, StringComparison.OrdinalIgnoreCase)));

                if (existing != null)
                {
                    existing.YardName = updatedYard.YardName;
                    existing.ShortName = updatedYard.ShortName;
                    existing.Location = updatedYard.Location;
                    existing.Address = updatedYard.Address;
                    existing.ContactNumber = updatedYard.ContactNumber;
                    existing.TotalShops = updatedYard.TotalShopsNumeric + "+ Shops";
                    existing.TotalShopsNumeric = updatedYard.TotalShopsNumeric;
                    existing.EstablishedYear = updatedYard.EstablishedYear;
                    if (!string.IsNullOrEmpty(updatedYard.ImageUrl))
                    {
                        existing.ImageUrl = updatedYard.ImageUrl;
                    }
                }
            }
        }

        public static void UpdateYardImage(string yardId, string imageUrl)
        {
            DbHelper.UpdateYardImage(yardId, imageUrl);
            lock (_lock)
            {
                var existing = _yards.FirstOrDefault(y => y.YardId.Equals(yardId, StringComparison.OrdinalIgnoreCase) ||
                                                          y.ShortName.Equals(yardId, StringComparison.OrdinalIgnoreCase));
                if (existing != null)
                {
                    existing.ImageUrl = imageUrl;
                }
            }
        }

        public static void DeleteYard(string yardId)
        {
            DbHelper.DeleteYard(yardId);
            lock (_lock)
            {
                _yards.RemoveAll(y => y.YardId.Equals(yardId, StringComparison.OrdinalIgnoreCase));
            }
        }

        public static List<CropModel> GetAllCrops()
        {
            var dbList = DbHelper.GetAllCrops();
            if (dbList != null && dbList.Count > 0)
            {
                lock (_lock) { _crops = dbList; }
                return dbList;
            }
            lock (_lock)
            {
                return new List<CropModel>(_crops);
            }
        }

        public static void AddCrop(CropModel crop)
        {
            DbHelper.AddCrop(crop);
            lock (_lock)
            {
                if (!_crops.Any(c => c.CropId.Equals(crop.CropId, StringComparison.OrdinalIgnoreCase)))
                {
                    _crops.Add(crop);
                }
            }
        }

        public static void ToggleCropStatus(string cropId)
        {
            DbHelper.ToggleCropStatus(cropId);
            lock (_lock)
            {
                var crop = _crops.FirstOrDefault(c => c.CropId.Equals(cropId, StringComparison.OrdinalIgnoreCase));
                if (crop != null)
                {
                    crop.Status = (crop.Status == "Active") ? "Inactive" : "Active";
                }
            }
        }

        public static List<MarketRateModel> GetDailyMarketRates(string yard = "")
        {
            var dbList = DbHelper.GetDailyMarketRates(yard);
            if (dbList != null && dbList.Count > 0)
            {
                lock (_lock) { _marketRates = dbList; }
                return dbList;
            }
            lock (_lock)
            {
                if (!string.IsNullOrEmpty(yard))
                {
                    return _marketRates.Where(r => r.YardId.Equals(yard, StringComparison.OrdinalIgnoreCase) ||
                                                   r.YardName.IndexOf(yard, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
                }
                return new List<MarketRateModel>(_marketRates);
            }
        }

        public static MarketRateModel GetRateByCrop(string cropId)
        {
            var rate = DbHelper.GetRateByCrop(cropId);
            if (rate != null) return rate;
            lock (_lock)
            {
                if (string.IsNullOrEmpty(cropId)) return _marketRates.FirstOrDefault();
                var r = _marketRates.FirstOrDefault(x => x.CropId.Equals(cropId, StringComparison.OrdinalIgnoreCase));
                return r ?? _marketRates.FirstOrDefault();
            }
        }

        public static MarketRateModel GetRate(string cropId, string yardId)
        {
            var rate = DbHelper.GetRate(cropId, yardId);
            if (rate != null) return rate;
            lock (_lock)
            {
                var r = _marketRates.FirstOrDefault(x => 
                    x.CropId.Equals(cropId, StringComparison.OrdinalIgnoreCase) && 
                    (string.IsNullOrEmpty(yardId) || x.YardId.Equals(yardId, StringComparison.OrdinalIgnoreCase)));
                return r ?? GetRateByCrop(cropId);
            }
        }

        public static void UpdateMarketRate(string cropId, string yardId, int arrival, decimal min, decimal avg, decimal max)
        {
            DbHelper.UpdateMarketRate(cropId, yardId, arrival, min, avg, max);
            lock (_lock)
            {
                var existing = _marketRates.FirstOrDefault(r => 
                    r.CropId.Equals(cropId, StringComparison.OrdinalIgnoreCase) && 
                    (string.IsNullOrEmpty(yardId) || r.YardId.Equals(yardId, StringComparison.OrdinalIgnoreCase)));
                
                if (existing != null)
                {
                    decimal prevAvg = existing.AvgPrice;
                    existing.ArrivalBags = arrival;
                    existing.MinPrice = min;
                    existing.AvgPrice = avg;
                    existing.MaxPrice = max;
                    existing.TotalQuantityKg = arrival * 20;
                    existing.PriceChange = avg - prevAvg;
                    if (prevAvg > 0)
                    {
                        existing.PercentageChange = Math.Round(((avg - prevAvg) / prevAvg) * 100, 2);
                    }
                    existing.Direction = existing.PriceChange >= 0 ? "Rise" : "Fall";
                    existing.LastUpdatedText = DateTime.Now.ToString("dd MMM yyyy, hh:mm tt");
                }
                else
                {
                    var crop = _crops.FirstOrDefault(c => c.CropId.Equals(cropId, StringComparison.OrdinalIgnoreCase));
                    var yard = _yards.FirstOrDefault(y => y.YardId.Equals(yardId, StringComparison.OrdinalIgnoreCase));
                    string cropName = crop != null ? crop.FullDisplayName : cropId;
                    string yardName = yard != null ? yard.YardName : "Rajkot Marketing Yard";

                    _marketRates.Add(new MarketRateModel
                    {
                        CropId = cropId,
                        CropDisplayName = cropName,
                        YardId = yardId ?? "rajkot",
                        YardName = yardName,
                        ArrivalBags = arrival,
                        TotalQuantityKg = arrival * 20,
                        MinPrice = min,
                        AvgPrice = avg,
                        MaxPrice = max,
                        PriceChange = 0,
                        PercentageChange = 0,
                        Direction = "Rise",
                        LastUpdatedText = DateTime.Now.ToString("dd MMM yyyy, hh:mm tt")
                    });
                }
            }
        }

        public static List<MarketRateModel> GetTopGainers(string yard = "")
        {
            var dbList = DbHelper.GetTopGainers(yard);
            if (dbList != null && dbList.Count > 0) return dbList;
            lock (_lock)
            {
                var list = _marketRates.Where(r => r.Direction == "Rise" || r.PriceChange > 0);
                if (!string.IsNullOrEmpty(yard))
                {
                    list = list.Where(r => r.YardId.Equals(yard, StringComparison.OrdinalIgnoreCase) ||
                                           r.YardName.IndexOf(yard, StringComparison.OrdinalIgnoreCase) >= 0);
                }
                return list.OrderByDescending(r => r.PriceChange).ToList();
            }
        }

        public static List<MarketRateModel> GetTopLosers(string yard = "")
        {
            var dbList = DbHelper.GetTopLosers(yard);
            if (dbList != null && dbList.Count > 0) return dbList;
            lock (_lock)
            {
                var list = _marketRates.Where(r => r.Direction == "Fall" || r.PriceChange < 0);
                if (!string.IsNullOrEmpty(yard))
                {
                    list = list.Where(r => r.YardId.Equals(yard, StringComparison.OrdinalIgnoreCase) ||
                                           r.YardName.IndexOf(yard, StringComparison.OrdinalIgnoreCase) >= 0);
                }
                return list.OrderBy(r => r.PriceChange).ToList();
            }
        }

        public static List<PriceHistoryModel> Get7DayHistory(string cropId = "wheat", string yardId = "")
        {
            var dbList = DbHelper.Get7DayHistory(cropId, yardId);
            if (dbList != null && dbList.Count >= 7) return dbList;
            if (dbList != null && dbList.Count > 0) return dbList;
            return DbHelper.GenerateRealistic7DayHistory(cropId, yardId);
        }

        public static List<ShopModel> GetAllShops(string yard = "", string search = "")
        {
            var dbList = DbHelper.GetAllShops(yard, search);
            if (dbList != null && dbList.Count > 0)
            {
                lock (_lock) { _shops = dbList; }
                return dbList;
            }
            lock (_lock)
            {
                var query = _shops.AsEnumerable();
                if (!string.IsNullOrEmpty(yard))
                {
                    query = query.Where(s => s.AssociatedYard.IndexOf(yard, StringComparison.OrdinalIgnoreCase) >= 0);
                }
                if (!string.IsNullOrWhiteSpace(search))
                {
                    string term = search.Trim();
                    query = query.Where(s => s.ShopName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                             s.AssociatedYard.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                             s.ContactNumber.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0);
                }
                return query.ToList();
            }
        }

        public static ShopModel GetShopById(int shopId)
        {
            var dbShop = DbHelper.GetShopById(shopId);
            if (dbShop != null) return dbShop;

            lock (_lock)
            {
                return _shops.FirstOrDefault(s => s.ShopId == shopId);
            }
        }

        public static void AddShop(ShopModel shop)
        {
            DbHelper.AddShop(shop);
            lock (_lock)
            {
                shop.ShopId = _shops.Count > 0 ? _shops.Max(s => s.ShopId) + 1 : 1;
                _shops.Add(shop);
            }
        }

        public static void UpdateShop(ShopModel shop)
        {
            DbHelper.UpdateShop(shop);
            lock (_lock)
            {
                var existing = _shops.FirstOrDefault(s => s.ShopId == shop.ShopId);
                if (existing != null)
                {
                    existing.ShopNumber = shop.ShopNumber;
                    existing.ShopName = shop.ShopName;
                    existing.OwnerName = shop.OwnerName;
                    existing.ContactNumber = shop.ContactNumber;
                    existing.AssociatedYard = shop.AssociatedYard;
                    existing.Status = shop.Status;
                    existing.IsTrusted = shop.Status == "Active";
                }
            }
        }

        public static void DeleteShop(int shopId)
        {
            DbHelper.DeleteShop(shopId);
            lock (_lock)
            {
                _shops.RemoveAll(s => s.ShopId == shopId);
            }
        }

        public static void ToggleShopStatus(int shopId)
        {
            DbHelper.ToggleShopStatus(shopId);
            lock (_lock)
            {
                var shop = _shops.FirstOrDefault(s => s.ShopId == shopId);
                if (shop != null)
                {
                    shop.Status = (shop.Status == "Active") ? "Suspended" : "Active";
                }
            }
        }

        public static void AddUser(UserModel user)
        {
            lock (_lock)
            {
                if (!_users.Any(u => u.Email.Equals(user.Email, StringComparison.OrdinalIgnoreCase)))
                {
                    if (user.UserId <= 0)
                    {
                        user.UserId = _users.Count > 0 ? _users.Max(u => u.UserId) + 1 : 1;
                    }
                    _users.Add(user);
                }
            }
        }

        public static List<UserModel> GetPredefinedUsers()
        {
            lock (_lock)
            {
                return new List<UserModel>(_users);
            }
        }

        public static List<UserModel> GetAllUsers()
        {
            var dbList = DbHelper.GetAllUsers();
            if (dbList != null && dbList.Count > 0)
            {
                lock (_lock) { _users = dbList; }
                return dbList;
            }
            lock (_lock)
            {
                return new List<UserModel>(_users);
            }
        }

        public static void ToggleUserStatus(int userId)
        {
            DbHelper.ToggleUserStatus(userId);
            lock (_lock)
            {
                var user = _users.FirstOrDefault(u => u.UserId == userId);
                if (user != null)
                {
                    user.Status = (user.Status == "Active") ? "Blocked" : "Active";
                }
            }
        }

        public static List<AlertModel> GetAllAlerts()
        {
            var dbList = DbHelper.GetAllAlerts();
            if (dbList != null && dbList.Count > 0)
            {
                lock (_lock) { _alerts = dbList; }
                return dbList;
            }
            lock (_lock)
            {
                return new List<AlertModel>(_alerts);
            }
        }

        public static List<AlertModel> GetActiveAlerts()
        {
            var dbList = DbHelper.GetActiveAlerts();
            if (dbList != null && dbList.Count > 0) return dbList;
            lock (_lock)
            {
                return _alerts.Where(a => a.Status.Equals("Active", StringComparison.OrdinalIgnoreCase)).ToList();
            }
        }

        public static AlertModel GetLatestAlert()
        {
            var alert = DbHelper.GetLatestAlert();
            if (alert != null) return alert;
            lock (_lock)
            {
                return _alerts.FirstOrDefault(a => a.Status.Equals("Active", StringComparison.OrdinalIgnoreCase));
            }
        }

        public static void AddAlert(AlertModel alert)
        {
            DbHelper.AddAlert(alert);
            lock (_lock)
            {
                alert.AlertId = _alerts.Count + 1;
                _alerts.Insert(0, alert);
            }
        }

        public static void DeleteAlert(int alertId)
        {
            DbHelper.DeleteAlert(alertId);
            lock (_lock)
            {
                _alerts.RemoveAll(a => a.AlertId == alertId);
            }
        }

        public static List<MarketRateModel> SearchCrops(string query)
        {
            var rates = GetDailyMarketRates();
            if (string.IsNullOrWhiteSpace(query))
            {
                return rates;
            }

            string q = query.Trim().ToLowerInvariant();

            if (q.Contains("garlic") || q.Contains("lasan"))
            {
                var garlicRates = rates.Where(r => r.CropId.Equals("garlic", StringComparison.OrdinalIgnoreCase)).ToList();
                if (garlicRates.Count > 0) return garlicRates;
            }

            return rates.Where(r => r.CropDisplayName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                   r.YardName.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
        }

        public static List<MarketRateModel> FilterAndSort(string sortBy, List<string> selectedYards)
        {
            var query = GetDailyMarketRates().AsEnumerable();

            if (selectedYards != null && selectedYards.Count > 0)
            {
                query = query.Where(r => selectedYards.Any(y => r.YardName.IndexOf(y, StringComparison.OrdinalIgnoreCase) >= 0));
            }

            if (sortBy == "HighToLow")
            {
                query = query.OrderByDescending(r => r.AvgPrice);
            }
            else if (sortBy == "LowToHigh")
            {
                query = query.OrderBy(r => r.AvgPrice);
            }
            else
            {
                query = query.OrderByDescending(r => r.ArrivalBags);
            }

            return query.ToList();
        }

        public static bool ResetPassword(string identifier, string newPassword)
        {
            return DbHelper.ResetUserPassword(identifier, newPassword);
        }

        public static void UpdateCurrentUser(string name, string phone, string email, string cityLocation, string role = null)
        {
            DbHelper.UpdateUserProfile(CurrentUser != null ? CurrentUser.UserId : 1, name, phone, email, cityLocation, role);
            lock (_lock)
            {
                if (CurrentUser == null)
                {
                    CurrentUser = new UserModel(1, name, email, phone, role ?? "Farmer", "Active", cityLocation);
                }
                else
                {
                    CurrentUser.FullName = name;
                    CurrentUser.MobileNumber = phone;
                    CurrentUser.Email = email;
                    CurrentUser.CityLocation = cityLocation;
                    if (!string.IsNullOrEmpty(role))
                    {
                        CurrentUser.Role = role;
                    }
                }
                DefaultYard = cityLocation;
            }
        }
    }
}
