using DataLayer.Database.Entities;

namespace DataLayer.Constants
{
    public class EntityValues
    {
        public static readonly Dictionary<int, OrganizationRole> OrganizationRoles = new()
        {
            [1] = new OrganizationRole { Id = 1, Name = "Admin" },
            [2] = new OrganizationRole { Id = 2, Name = "Member" }
        };

        public static readonly Dictionary<int, OrganizationCompanyRole> OrganizationCompanyRoles = new()
        {
            [1] = new OrganizationCompanyRole { Id = 1, Name = "Write" },
            [2] = new OrganizationCompanyRole { Id = 2, Name = "Read" }
        };

        public static readonly Dictionary<int, DealMilestoneStatus> DealMilestoneStatuses = new()
        {
            [1] = new DealMilestoneStatus { Id = 1, Name = "Not Started" },
            [2] = new DealMilestoneStatus { Id = 2, Name = "In Progress" },
            [3] = new DealMilestoneStatus { Id = 3, Name = "Blocked" },
            [4] = new DealMilestoneStatus { Id = 4, Name = "Done" },
            [5] = new DealMilestoneStatus { Id = 5, Name = "Canceled" }
        };

        public static readonly Dictionary<int, DealPriority> DealPriorities = new()
        {
            [1] = new DealPriority { Id = 1, Name = "P1" },
            [2] = new DealPriority { Id = 2, Name = "P2" },
            [3] = new DealPriority { Id = 3, Name = "P3" }
        };

        public static readonly Dictionary<int, DealProgress> DealProgresses = new()
        {
            [1] = new DealProgress { Id = 1, Name = "Initial Assesment" },
            [2] = new DealProgress { Id = 2, Name = "Level 2 Assesment" },
            [3] = new DealProgress { Id = 3, Name = "LOI / Exclusivity" },
            [4] = new DealProgress { Id = 4, Name = "Final Agreements" },
            [5] = new DealProgress { Id = 5, Name = "Closing" },
            [6] = new DealProgress { Id = 6, Name = "Post-Close Integration" },
            [7] = new DealProgress { Id = 7, Name = "Closed Won" }
        };

        public static readonly Dictionary<int, DealStatus> DealStatuses = new()
        {
            [1] = new DealStatus { Id = 1, Name = "Active" },
            [2] = new DealStatus { Id = 2, Name = "Paused" },
            [3] = new DealStatus { Id = 3, Name = "Discontinued" },
            [4] = new DealStatus { Id = 4, Name = "Archived" }
        };

        public static readonly Dictionary<int, DealIndustry> DealIndustries = new()
        {
            [1] = new DealIndustry { Id = 1, Name = "AI & Machine Learning" },
            [2] = new DealIndustry { Id = 2, Name = "Analytics & Business Intelligence" },
            [3] = new DealIndustry { Id = 3, Name = "Augmented Reality & Virtual Reality" },
            [4] = new DealIndustry { Id = 4, Name = "Cloud Infrastructure" },
            [5] = new DealIndustry { Id = 5, Name = "Cybersecurity" },
            [6] = new DealIndustry { Id = 6, Name = "Data & Digital Platforms" },
            [7] = new DealIndustry { Id = 7, Name = "Developer Tools & DevOps" },
            [8] = new DealIndustry { Id = 8, Name = "Enterprise SaaS" },
            [9] = new DealIndustry { Id = 9, Name = "Fintech Software" },
            [10] = new DealIndustry { Id = 10, Name = "HealthTech Software" },
            [11] = new DealIndustry { Id = 11, Name = "Martech & AdTech" },
            [12] = new DealIndustry { Id = 12, Name = "Mobile Apps" },
            [13] = new DealIndustry { Id = 13, Name = "Networking & Communications Software" },
            [14] = new DealIndustry { Id = 14, Name = "Open Source Platforms" },
            [15] = new DealIndustry { Id = 15, Name = "PropTech Software" },
            [16] = new DealIndustry { Id = 16, Name = "RegTech" },
            [17] = new DealIndustry { Id = 17, Name = "Robotics & Automation Software" },
            [18] = new DealIndustry { Id = 18, Name = "Security Software" },
            [19] = new DealIndustry { Id = 19, Name = "Supply Chain & Logistics Tech" },
            [20] = new DealIndustry { Id = 20, Name = "Vertical SaaS" },
            [21] = new DealIndustry { Id = 21, Name = "Consumer Goods" },
            [22] = new DealIndustry { Id = 22, Name = "Consumer Products" },
            [23] = new DealIndustry { Id = 23, Name = "Biotech & Pharmaceuticals" },
            [24] = new DealIndustry { Id = 24, Name = "Healthcare Services" },
            [25] = new DealIndustry { Id = 25, Name = "HealthTech" },
            [26] = new DealIndustry { Id = 26, Name = "Medical Devices & Equipment" },
            [27] = new DealIndustry { Id = 27, Name = "Diagnostics & Testing" },
            [28] = new DealIndustry { Id = 28, Name = "Senior Care & Assisted Living" },
            [29] = new DealIndustry { Id = 29, Name = "Specialty Clinics" },
            [30] = new DealIndustry { Id = 30, Name = "Aerospace & Defense Manufacturing" },
            [31] = new DealIndustry { Id = 31, Name = "Chemicals & Advanced Materials" },
            [32] = new DealIndustry { Id = 32, Name = "Construction & Building Products" },
            [33] = new DealIndustry { Id = 33, Name = "Industrial Automation & Robotics" },
            [34] = new DealIndustry { Id = 34, Name = "Machinery & Equipment" },
            [35] = new DealIndustry { Id = 35, Name = "Packaging & Components" },
            [36] = new DealIndustry { Id = 36, Name = "Specialty Manufacturing" },
            [37] = new DealIndustry { Id = 37, Name = "Accounting & Finance Services" },
            [38] = new DealIndustry { Id = 38, Name = "Advertising & Marketing Services" },
            [39] = new DealIndustry { Id = 39, Name = "Architecture & Engineering Services" },
            [40] = new DealIndustry { Id = 40, Name = "Business Process Outsourcing" },
            [41] = new DealIndustry { Id = 41, Name = "Consulting & Advisory" },
            [42] = new DealIndustry { Id = 42, Name = "Human Capital Tech & Services" },
            [43] = new DealIndustry { Id = 43, Name = "Legal Services & LegalTech" },
            [44] = new DealIndustry { Id = 44, Name = "Consumer Services" },
            [45] = new DealIndustry { Id = 45, Name = "Asset Management" },
            [46] = new DealIndustry { Id = 46, Name = "Banking Services" },
            [47] = new DealIndustry { Id = 47, Name = "Corporate Finance & Advisory" },
            [48] = new DealIndustry { Id = 48, Name = "Insurance & InsurTech" },
            [49] = new DealIndustry { Id = 49, Name = "Lending & Credit Platforms" },
            [50] = new DealIndustry { Id = 50, Name = "Payments & Fintech" },
            [51] = new DealIndustry { Id = 51, Name = "Wealth & Investment Tech" },
            [52] = new DealIndustry { Id = 52, Name = "Clean & Renewable Energy" },
            [53] = new DealIndustry { Id = 53, Name = "Energy Services" },
            [54] = new DealIndustry { Id = 54, Name = "Environmental Services & Sustainability" },
            [55] = new DealIndustry { Id = 55, Name = "Waste Management & Recycling" },
            [56] = new DealIndustry { Id = 56, Name = "E-Commerce Retail" },
            [57] = new DealIndustry { Id = 57, Name = "3PL & Supply Chain Services" },
            [58] = new DealIndustry { Id = 58, Name = "Freight & Shipping" },
            [59] = new DealIndustry { Id = 59, Name = "Transportation Tech" },
            [60] = new DealIndustry { Id = 60, Name = "Warehousing & Distribution" },
            [61] = new DealIndustry { Id = 61, Name = "Commercial Real Estate" },
            [62] = new DealIndustry { Id = 62, Name = "Construction Services" },
            [63] = new DealIndustry { Id = 63, Name = "Development & Property Management" },
            [64] = new DealIndustry { Id = 64, Name = "PropTech Platform" },
            [65] = new DealIndustry { Id = 65, Name = "Food & Beverage" },
            [66] = new DealIndustry { Id = 66, Name = "Telecommunications Services" },
            [67] = new DealIndustry { Id = 67, Name = "Broadband & Wireless Services" },
            [68] = new DealIndustry { Id = 68, Name = "IoT & Connectivity Platforms" },
            [69] = new DealIndustry { Id = 69, Name = "Digital Media" },
            [70] = new DealIndustry { Id = 70, Name = "Entertainment Content Production" },
            [71] = new DealIndustry { Id = 71, Name = "Gaming & eSports" },
            [72] = new DealIndustry { Id = 72, Name = "Streaming Platforms" },
            [73] = new DealIndustry { Id = 73, Name = "Hospitality & Leisure" },
            [74] = new DealIndustry { Id = 74, Name = "AgriTech" },
            [75] = new DealIndustry { Id = 75, Name = "Farming & Agribusiness" },
            [76] = new DealIndustry { Id = 76, Name = "Food Production & Processing" },
            [77] = new DealIndustry { Id = 77, Name = "Other" },
            [78] = new DealIndustry { Id = 78, Name = "Personal Care & Wellness" }
        };
    }
}
