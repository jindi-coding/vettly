export type CapabilityFieldType = "checkbox" | "select" | "multiselect" | "number";

export type CapabilityField = {
  key: string;
  label: string;
  type: CapabilityFieldType;
  options?: string[];
};

const E_HAILING_DRIVER_FIELDS: CapabilityField[] = [
  {
    key: "licenseType",
    label: "License type",
    type: "select",
    options: ["Code 8", "Code 10", "Code 14"]
  },
  { key: "pdpValid", label: "PDP (Professional Driving Permit) valid", type: "checkbox" },
  { key: "yearsDriverExperience", label: "Years driving experience", type: "number" },
  {
    key: "ehailingExperience",
    label: "E-hailing experience (Uber, Bolt, inDrive)",
    type: "checkbox"
  },
  { key: "longDistanceExperience", label: "Long-distance experience", type: "checkbox" }
];

const COURIER_DRIVER_FIELDS: CapabilityField[] = [
  { key: "licenseType", label: "License type", type: "select", options: ["Code 8", "Code 10"] },
  { key: "pdpValid", label: "PDP (Professional Driving Permit) valid", type: "checkbox" },
  { key: "yearsDriverExperience", label: "Years courier driving experience", type: "number" },
  { key: "motorcycleDelivery", label: "Motorcycle delivery", type: "checkbox" },
  { key: "vehicleDelivery", label: "Vehicle delivery", type: "checkbox" },
  { key: "localDelivery", label: "Local area delivery", type: "checkbox" },
  { key: "temperatureSensitiveGoods", label: "Temperature-sensitive goods", type: "checkbox" }
];

export const DEFAULT_GENERAL_CAPABILITY_FIELDS: CapabilityField[] = [
  { key: "yearsExperience", label: "Years experience in this occupation", type: "number" },
  { key: "fullTimeAvailable", label: "Full-time availability", type: "checkbox" },
  { key: "partTimeAvailable", label: "Part-time availability", type: "checkbox" },
  { key: "weekendAvailable", label: "Weekend availability", type: "checkbox" },
  { key: "ownEquipment", label: "Own equipment or supplies", type: "checkbox" },
  { key: "clientFacingExperience", label: "Client-facing experience", type: "checkbox" }
];

export const GENERAL_CAPABILITY_CONFIG: Record<string, CapabilityField[]> = {
  "E-hailing Driver": E_HAILING_DRIVER_FIELDS,
  Driver: E_HAILING_DRIVER_FIELDS,
  "Taxi Driver": [
    { key: "licenseType", label: "License type", type: "select", options: ["Code 10", "Code 14"] },
    { key: "pdpValid", label: "PDP (Professional Driving Permit) valid", type: "checkbox" },
    { key: "yearsDriverExperience", label: "Years taxi driving experience", type: "number" },
    {
      key: "vehicleType",
      label: "Vehicle type",
      type: "select",
      options: ["Sedan", "Minibus", "Minibus Taxi (16-seater)", "SUV"]
    },
    { key: "metered", label: "Metered taxi experience", type: "checkbox" },
    {
      key: "ehailingExperience",
      label: "E-hailing experience (Uber, Bolt, inDrive)",
      type: "checkbox"
    },
    { key: "airportTransfers", label: "Airport transfers experience", type: "checkbox" },
    { key: "nightShiftAvailable", label: "Night shift available", type: "checkbox" }
  ],
  "Courier Driver": COURIER_DRIVER_FIELDS,
  Courier: COURIER_DRIVER_FIELDS,
  "Truck Driver": [
    { key: "licenseType", label: "License type", type: "select", options: ["Code 10", "Code 14"] },
    { key: "pdpValid", label: "PDP (Professional Driving Permit) valid", type: "checkbox" },
    { key: "yearsDriverExperience", label: "Years truck driving experience", type: "number" },
    { key: "longDistanceExperience", label: "Long-distance experience", type: "checkbox" },
    { key: "crossBorderExperience", label: "Cross-border experience", type: "checkbox" },
    { key: "hazmatExperience", label: "Hazmat / dangerous goods experience", type: "checkbox" }
  ],
  Cleaner: [
    { key: "houseCleaning", label: "House / residential cleaning", type: "checkbox" },
    { key: "deepCleaning", label: "Deep cleaning", type: "checkbox" },
    { key: "officeCleaning", label: "Office / commercial cleaning", type: "checkbox" },
    { key: "laundryIroning", label: "Laundry and ironing", type: "checkbox" },
    { key: "airbnbTurnover", label: "Airbnb / short-term rental turnover", type: "checkbox" },
    { key: "carpetCleaning", label: "Carpet / upholstery cleaning", type: "checkbox" },
    { key: "ownCleaningSupplies", label: "Own cleaning supplies", type: "checkbox" }
  ],
  Gardener: [
    { key: "grassCutting", label: "Grass cutting / lawn mowing", type: "checkbox" },
    { key: "treeTrimming", label: "Tree and hedge trimming", type: "checkbox" },
    { key: "gardenMaintenance", label: "General garden maintenance", type: "checkbox" },
    { key: "wasteRemoval", label: "Garden waste removal", type: "checkbox" },
    { key: "irrigation", label: "Irrigation systems", type: "checkbox" },
    { key: "ownTools", label: "Own tools / equipment", type: "checkbox" }
  ],
  Caretaker: [
    { key: "propertyCare", label: "Property care and maintenance", type: "checkbox" },
    { key: "cleaningDuties", label: "Cleaning duties", type: "checkbox" },
    { key: "securityDuties", label: "Basic security duties", type: "checkbox" },
    { key: "liveInAvailable", label: "Live-in available", type: "checkbox" },
    { key: "maintenanceTasks", label: "Minor maintenance / repairs", type: "checkbox" }
  ],
  "Warehouse Worker": [
    { key: "heavyLifting", label: "Heavy lifting (25 kg+)", type: "checkbox" },
    { key: "shiftWork", label: "Shift work available", type: "checkbox" },
    { key: "pickingPacking", label: "Picking and packing", type: "checkbox" },
    { key: "stockHandling", label: "Stock handling / receiving", type: "checkbox" },
    { key: "rfScanning", label: "RF scanner experience", type: "checkbox" },
    { key: "coldStorage", label: "Cold storage environment", type: "checkbox" }
  ],
  "Forklift Operator": [
    { key: "forkliftLicenseValid", label: "Forklift license valid", type: "checkbox" },
    {
      key: "forkliftType",
      label: "Forklift type",
      type: "multiselect",
      options: ["Counterbalance", "Reach", "Order Picker", "Pallet Jack", "Side Loader"]
    },
    { key: "yearsForkliftExperience", label: "Years forklift experience", type: "number" },
    { key: "shiftWork", label: "Shift work available", type: "checkbox" },
    { key: "safetyTraining", label: "Warehouse safety training completed", type: "checkbox" }
  ],
  Caregiver: [
    { key: "elderlyCare", label: "Elderly care", type: "checkbox" },
    { key: "disabilitySupport", label: "Disability support", type: "checkbox" },
    { key: "recoverySupport", label: "Post-surgery / recovery support", type: "checkbox" },
    { key: "liveInAvailable", label: "Live-in available", type: "checkbox" },
    { key: "nightShiftAvailable", label: "Night shift available", type: "checkbox" },
    { key: "firstAidTrained", label: "First aid trained", type: "checkbox" }
  ],
  "Childcare Worker": [
    { key: "babyToddlerExperience", label: "Baby / toddler experience", type: "checkbox" },
    { key: "preschoolExperience", label: "Preschool age (3–5 years)", type: "checkbox" },
    { key: "schoolAgeExperience", label: "School age (6–12 years)", type: "checkbox" },
    { key: "schoolPickup", label: "School pickup and drop-off", type: "checkbox" },
    { key: "homeworkAssistance", label: "Homework assistance", type: "checkbox" },
    { key: "firstAidTrained", label: "First aid trained", type: "checkbox" },
    { key: "yearsExperience", label: "Years childcare experience", type: "number" }
  ],
  "Au Pair": [
    {
      key: "clientAgeGroups",
      label: "Age groups you care for",
      type: "multiselect",
      options: [
        "Infant (0–12 months)",
        "Toddler (1–3 years)",
        "Preschool (3–5 years)",
        "School-age (6–12 years)",
        "Teen (13+)"
      ]
    },
    { key: "infantCare", label: "Infant care (0–12 months)", type: "checkbox" },
    { key: "toddlerCare", label: "Toddler care (1–3 years)", type: "checkbox" },
    { key: "bathingDressing", label: "Bathing and dressing", type: "checkbox" },
    { key: "bedtimeRoutines", label: "Bedtime routines", type: "checkbox" },
    { key: "mealPreparation", label: "Meal preparation for children", type: "checkbox" },
    { key: "schoolPickupDropoff", label: "School pickup and drop-off", type: "checkbox" },
    { key: "homeworkAssistance", label: "Homework assistance", type: "checkbox" },
    { key: "activityPlanning", label: "Activity planning and facilitation", type: "checkbox" },
    {
      key: "lightHousekeeping",
      label: "Light housekeeping related to child care",
      type: "checkbox"
    },
    { key: "overnightCare", label: "Overnight / sleep-in care", type: "checkbox" },
    { key: "liveInAvailable", label: "Live-in available", type: "checkbox" },
    { key: "liveOutAvailable", label: "Live-out available", type: "checkbox" },
    { key: "driversLicense", label: "Driver's licence", type: "checkbox" },
    { key: "ownVehicle", label: "Own vehicle", type: "checkbox" },
    { key: "swimSupervision", label: "Swimming supervision", type: "checkbox" },
    {
      key: "specialNeedsExperience",
      label: "Special needs / disability experience",
      type: "checkbox"
    },
    { key: "firstAidTrained", label: "First aid trained", type: "checkbox" },
    {
      key: "languagesSpoken",
      label: "Languages spoken",
      type: "multiselect",
      options: ["English", "Afrikaans", "Zulu", "Xhosa", "Sotho", "Tswana", "Other"]
    },
    { key: "yearsExperience", label: "Years au pair experience", type: "number" }
  ],
  Babysitter: [
    {
      key: "clientAgeGroups",
      label: "Age groups you care for",
      type: "multiselect",
      options: [
        "Infant (0–12 months)",
        "Toddler (1–3 years)",
        "Preschool (3–5 years)",
        "School-age (6–12 years)",
        "Teen (13+)"
      ]
    },
    { key: "infantCare", label: "Infant care (0–12 months)", type: "checkbox" },
    { key: "toddlerCare", label: "Toddler care (1–3 years)", type: "checkbox" },
    { key: "bathingDressing", label: "Bathing and dressing", type: "checkbox" },
    { key: "bedtimeRoutines", label: "Bedtime routines", type: "checkbox" },
    { key: "mealPreparation", label: "Meal / snack preparation", type: "checkbox" },
    { key: "homeworkAssistance", label: "Homework assistance", type: "checkbox" },
    { key: "activityPlay", label: "Indoor and outdoor play activities", type: "checkbox" },
    { key: "eveningCare", label: "Evening babysitting", type: "checkbox" },
    { key: "overnightCare", label: "Overnight care", type: "checkbox" },
    { key: "weekendAvailability", label: "Weekend availability", type: "checkbox" },
    { key: "holidayCare", label: "School holiday care", type: "checkbox" },
    { key: "specialNeedsExperience", label: "Special needs experience", type: "checkbox" },
    { key: "firstAidTrained", label: "First aid trained", type: "checkbox" },
    { key: "ownTransport", label: "Own transport available", type: "checkbox" },
    { key: "yearsExperience", label: "Years babysitting experience", type: "number" }
  ],
  "ECD Practitioner": [
    {
      key: "ageGroups",
      label: "Age groups you work with",
      type: "multiselect",
      options: [
        "Infant / Toddler (0–2 years)",
        "Toddler (2–3 years)",
        "Junior Pre-school (3–4 years)",
        "Senior Pre-school (4–5 years)",
        "Grade R (5–6 years)"
      ]
    },
    { key: "developmentalAssessments", label: "Child developmental assessments", type: "checkbox" },
    { key: "learningProgramDesign", label: "Learning programme design", type: "checkbox" },
    { key: "schoolReadiness", label: "School readiness facilitation", type: "checkbox" },
    { key: "earlyLiteracy", label: "Early literacy and language development", type: "checkbox" },
    { key: "earlyNumeracy", label: "Early numeracy / mathematics", type: "checkbox" },
    { key: "creativeArts", label: "Creative arts and play-based learning", type: "checkbox" },
    { key: "behaviourManagement", label: "Positive behaviour management", type: "checkbox" },
    {
      key: "physicalDevelopment",
      label: "Gross and fine motor development activities",
      type: "checkbox"
    },
    { key: "healthNutrition", label: "Child health and nutrition knowledge", type: "checkbox" },
    {
      key: "specialNeedsInclusion",
      label: "Inclusive education and special needs support",
      type: "checkbox"
    },
    { key: "parentEngagement", label: "Parent and community engagement", type: "checkbox" },
    { key: "dailyReporting", label: "Daily reports and learning portfolios", type: "checkbox" },
    { key: "capsKnowledge", label: "CAPS / ECD curriculum knowledge", type: "checkbox" },
    { key: "safetyCompliance", label: "Child safety and OHS compliance", type: "checkbox" },
    { key: "firstAidTrained", label: "First aid trained", type: "checkbox" },
    { key: "classroomExperience", label: "ECD centre / classroom experience", type: "checkbox" },
    { key: "homeBasedECD", label: "Home-based ECD / crèche experience", type: "checkbox" },
    { key: "gradeRExperience", label: "Grade R teaching experience", type: "checkbox" },
    { key: "yearsExperience", label: "Years ECD experience", type: "number" }
  ],
  "Waiter/Waitress": [
    { key: "restaurantExperience", label: "Restaurant experience", type: "checkbox" },
    { key: "hotelExperience", label: "Hotel / lodge experience", type: "checkbox" },
    { key: "eventExperience", label: "Events / functions experience", type: "checkbox" },
    { key: "posExperience", label: "POS system experience", type: "checkbox" },
    { key: "wineFoodKnowledge", label: "Wine and food pairing knowledge", type: "checkbox" },
    { key: "shiftAvailability", label: "Flexible shift availability", type: "checkbox" }
  ],
  "Child Caregiver": [
    { key: "infantCare", label: "Infant care (0–12 months)", type: "checkbox" },
    { key: "toddlerCare", label: "Toddler care (1–3 years)", type: "checkbox" },
    { key: "preschoolExperience", label: "Preschool age (3–5 years)", type: "checkbox" },
    { key: "paediatricFirstAidTrained", label: "Paediatric first aid trained", type: "checkbox" },
    { key: "childcareCertification", label: "Childcare / ECD certification", type: "checkbox" },
    { key: "sleepRoutines", label: "Sleep and bedtime routines", type: "checkbox" },
    { key: "mealPrep", label: "Meal preparation for children", type: "checkbox" },
    { key: "playActivities", label: "Play and developmental activities", type: "checkbox" },
    { key: "behaviorManagement", label: "Positive behaviour management", type: "checkbox" },
    { key: "yearsExperience", label: "Years childcare experience", type: "number" }
  ],
  Barista: [
    {
      key: "coffeeTypes",
      label: "Coffee drinks prepared",
      type: "multiselect",
      options: [
        "Espresso",
        "Americano",
        "Cappuccino",
        "Flat White",
        "Latte",
        "Macchiato",
        "Cold Brew",
        "Pour Over",
        "French Press",
        "Specialty"
      ]
    },
    { key: "espressoPreparation", label: "Espresso machine operation", type: "checkbox" },
    { key: "milkTexturing", label: "Milk texturing and steaming", type: "checkbox" },
    { key: "latteArt", label: "Latte art", type: "checkbox" },
    {
      key: "specialtyCoffee",
      label: "Specialty / single-origin coffee knowledge",
      type: "checkbox"
    },
    {
      key: "coffeeBeanKnowledge",
      label: "Coffee bean origins and roast profiles",
      type: "checkbox"
    },
    { key: "grinderCalibration", label: "Coffee grinder calibration", type: "checkbox" },
    { key: "teaPreparation", label: "Tea preparation and service", type: "checkbox" },
    {
      key: "coldBeverages",
      label: "Cold beverage preparation (cold brew, iced, smoothies)",
      type: "checkbox"
    },
    {
      key: "equipmentMaintenance",
      label: "Commercial barista equipment maintenance",
      type: "checkbox"
    },
    { key: "posExperience", label: "POS system experience", type: "checkbox" },
    { key: "cashHandling", label: "Cash handling", type: "checkbox" },
    { key: "stockManagement", label: "Stock management and ordering", type: "checkbox" },
    { key: "highVolumePeakHour", label: "High-volume / peak-hour service", type: "checkbox" },
    { key: "cafeExperience", label: "Café / coffee shop experience", type: "checkbox" },
    { key: "eventMobileCatering", label: "Event or mobile catering experience", type: "checkbox" },
    { key: "foodSafetyCertified", label: "Food safety / hygiene certified", type: "checkbox" },
    { key: "yearsExperience", label: "Years barista experience", type: "number" }
  ],
  Bartender: [
    {
      key: "cocktailTypes",
      label: "Cocktail types served",
      type: "multiselect",
      options: [
        "Classic Cocktails",
        "Contemporary Cocktails",
        "Mocktails",
        "Shooters",
        "Long Drinks",
        "Craft Beer Service"
      ]
    },
    { key: "cocktailPreparation", label: "Cocktail preparation and mixing", type: "checkbox" },
    { key: "wineKnowledge", label: "Wine knowledge and service", type: "checkbox" },
    { key: "beerService", label: "Draught beer service", type: "checkbox" },
    { key: "spiritsKnowledge", label: "Spirits and liqueurs knowledge", type: "checkbox" },
    { key: "mocktailPreparation", label: "Mocktail preparation", type: "checkbox" },
    { key: "flairing", label: "Flair bartending", type: "checkbox" },
    { key: "stockControl", label: "Bar stock control and rotation", type: "checkbox" },
    { key: "barSetupBreakdown", label: "Bar setup and breakdown", type: "checkbox" },
    { key: "posExperience", label: "POS system experience", type: "checkbox" },
    { key: "cashHandling", label: "Cash handling", type: "checkbox" },
    { key: "responsibleAlcohol", label: "Responsible alcohol service", type: "checkbox" },
    {
      key: "licenseCompliance",
      label: "Liquor legislation compliance (Liquor Act)",
      type: "checkbox"
    },
    { key: "eventBarService", label: "Event and function bar service", type: "checkbox" },
    { key: "highVolumeBar", label: "High-volume bar experience", type: "checkbox" },
    { key: "nightclubExperience", label: "Nightclub / lounge experience", type: "checkbox" },
    { key: "hotelBarExperience", label: "Hotel / fine dining bar experience", type: "checkbox" },
    { key: "foodSafetyCertified", label: "Food safety / hygiene certified", type: "checkbox" },
    { key: "yearsExperience", label: "Years bartending experience", type: "number" }
  ],
  "Kitchen Assistant": [
    { key: "foodPrep", label: "Food preparation and mise en place", type: "checkbox" },
    { key: "vegetablePrep", label: "Vegetable and salad preparation", type: "checkbox" },
    { key: "meatPrep", label: "Meat and protein preparation", type: "checkbox" },
    { key: "dishwashing", label: "Commercial dishwashing and pot washing", type: "checkbox" },
    { key: "kitchenCleaning", label: "Kitchen deep cleaning", type: "checkbox" },
    { key: "stockRotation", label: "Stock rotation and FIFO", type: "checkbox" },
    { key: "deliveryHandling", label: "Delivery receiving and stock handling", type: "checkbox" },
    { key: "foodStorage", label: "Food storage and temperature monitoring", type: "checkbox" },
    { key: "allergenAwareness", label: "Allergen awareness", type: "checkbox" },
    { key: "wasteManagement", label: "Waste management and disposal", type: "checkbox" },
    { key: "fryer", label: "Deep fryer operation", type: "checkbox" },
    { key: "commercialOven", label: "Commercial oven / steamer operation", type: "checkbox" },
    { key: "heavyLifting", label: "Heavy lifting (20 kg+)", type: "checkbox" },
    { key: "shiftWork", label: "Shift work availability", type: "checkbox" },
    { key: "foodSafetyCertified", label: "Food safety / hygiene certified", type: "checkbox" },
    { key: "yearsExperience", label: "Years kitchen experience", type: "number" }
  ],
  Cook: [
    {
      key: "cuisineTypes",
      label: "Cuisine types",
      type: "multiselect",
      options: [
        "South African",
        "Continental",
        "African",
        "Italian",
        "Asian",
        "BBQ / Braai",
        "Pastry / Baking",
        "Fast Food",
        "Catering / Bulk",
        "Health / Dietary"
      ]
    },
    { key: "menuPlanning", label: "Menu planning and costing", type: "checkbox" },
    { key: "saucesStocks", label: "Sauces and stocks preparation", type: "checkbox" },
    { key: "grillBraai", label: "Grill / braai work", type: "checkbox" },
    { key: "deepFrying", label: "Deep frying", type: "checkbox" },
    { key: "ovensRoasting", label: "Oven roasting and baking", type: "checkbox" },
    { key: "pastryBaking", label: "Pastry and baking", type: "checkbox" },
    { key: "saladsStarters", label: "Salads and starters", type: "checkbox" },
    { key: "desserts", label: "Dessert preparation", type: "checkbox" },
    { key: "portionControl", label: "Portion control and plating", type: "checkbox" },
    { key: "batchCooking", label: "Batch cooking and catering volumes", type: "checkbox" },
    {
      key: "dietaryRequirements",
      label: "Dietary requirements (halaal, kosher, vegan, gluten-free)",
      type: "checkbox"
    },
    { key: "allergenAwareness", label: "Allergen awareness and labelling", type: "checkbox" },
    { key: "foodStorage", label: "Food storage, FIFO, and temperature control", type: "checkbox" },
    { key: "haccpKnowledge", label: "HACCP / food safety system knowledge", type: "checkbox" },
    { key: "highVolumeKitchen", label: "High-volume kitchen experience", type: "checkbox" },
    { key: "ownKnives", label: "Own professional knives", type: "checkbox" },
    { key: "shiftWork", label: "Shift work availability", type: "checkbox" },
    { key: "foodSafetyCertified", label: "Food safety / hygiene certified", type: "checkbox" },
    { key: "yearsExperience", label: "Years cooking experience", type: "number" }
  ],
  "Catering Assistant": [
    { key: "eventSetupTeardown", label: "Event setup and teardown", type: "checkbox" },
    { key: "buffetService", label: "Buffet setup and service", type: "checkbox" },
    { key: "foodPlating", label: "Food plating and presentation", type: "checkbox" },
    { key: "beverageService", label: "Beverage service at events", type: "checkbox" },
    { key: "foodPortioning", label: "Food portioning and distribution", type: "checkbox" },
    {
      key: "transportOfFood",
      label: "Food transportation and delivery to events",
      type: "checkbox"
    },
    { key: "equipmentSetup", label: "Catering equipment setup and breakdown", type: "checkbox" },
    { key: "dishwashing", label: "Dishwashing and equipment cleaning", type: "checkbox" },
    { key: "heavyLifting", label: "Heavy lifting and carrying", type: "checkbox" },
    { key: "outdoorCatering", label: "Outdoor / on-site catering experience", type: "checkbox" },
    { key: "corporateEvents", label: "Corporate event catering experience", type: "checkbox" },
    { key: "weddingEvents", label: "Wedding / formal event catering", type: "checkbox" },
    { key: "ownTransport", label: "Own transport available", type: "checkbox" },
    { key: "foodSafetyCertified", label: "Food safety / hygiene certified", type: "checkbox" },
    { key: "yearsExperience", label: "Years catering experience", type: "number" }
  ],
  "Restaurant Supervisor": [
    {
      key: "restaurantType",
      label: "Restaurant / venue type",
      type: "multiselect",
      options: [
        "Fine Dining",
        "Casual Dining",
        "Fast Food / QSR",
        "Hotel Restaurant",
        "Café",
        "Events / Functions"
      ]
    },
    {
      key: "teamSizeManaged",
      label: "Team size managed",
      type: "select",
      options: ["1–5 staff", "6–10 staff", "11–20 staff", "20+ staff"]
    },
    { key: "shiftManagement", label: "Shift management and staff scheduling", type: "checkbox" },
    { key: "teamLeadership", label: "Team leadership and motivation", type: "checkbox" },
    { key: "staffTraining", label: "Staff training and development", type: "checkbox" },
    { key: "performanceManagement", label: "Staff performance management", type: "checkbox" },
    { key: "customerComplaintRes", label: "Customer complaint resolution", type: "checkbox" },
    { key: "tableManagement", label: "Table management and floor operations", type: "checkbox" },
    { key: "reservationManagement", label: "Reservation management", type: "checkbox" },
    { key: "posManagement", label: "POS system and daily reports", type: "checkbox" },
    { key: "cashupProcedures", label: "Cashup and end-of-day procedures", type: "checkbox" },
    { key: "stockControl", label: "Food and beverage stock control", type: "checkbox" },
    { key: "supplierRelations", label: "Supplier orders and relations", type: "checkbox" },
    { key: "openingClosing", label: "Opening and closing procedures", type: "checkbox" },
    { key: "qualityControl", label: "Food and service quality control", type: "checkbox" },
    {
      key: "healthSafetyCompliance",
      label: "Health, safety, and hygiene compliance",
      type: "checkbox"
    },
    { key: "menuKnowledge", label: "Menu knowledge and staff briefings", type: "checkbox" },
    { key: "eventCoordination", label: "Function and event coordination", type: "checkbox" },
    { key: "foodSafetyCertified", label: "Food safety / hygiene certified", type: "checkbox" },
    { key: "yearsExperience", label: "Years supervisory experience", type: "number" }
  ],
  Chef: [
    {
      key: "cuisineTypes",
      label: "Cuisine types",
      type: "multiselect",
      options: [
        "South African",
        "Italian",
        "French",
        "Asian",
        "Mediterranean",
        "BBQ / Braai",
        "Pastry / Baking",
        "Health / Dietary"
      ]
    },
    { key: "restaurantKitchen", label: "Restaurant kitchen experience", type: "checkbox" },
    { key: "cateringExperience", label: "Catering / events experience", type: "checkbox" },
    { key: "foodSafetyCertified", label: "Food safety / hygiene certified", type: "checkbox" },
    { key: "ownKnives", label: "Own professional knives", type: "checkbox" },
    {
      key: "dietarySpecializations",
      label: "Dietary specializations (halaal, kosher, vegan)",
      type: "checkbox"
    }
  ],
  "Hair Stylist": [
    {
      key: "clientTypes",
      label: "Client types served",
      type: "multiselect",
      options: ["Men", "Women", "Children"]
    },
    { key: "hairCutting", label: "Hair cutting & trimming", type: "checkbox" },
    { key: "hairColoring", label: "Hair colouring & highlights", type: "checkbox" },
    { key: "chemicalTreatments", label: "Chemical treatments", type: "checkbox" },
    { key: "balayage", label: "Balayage & ombré", type: "checkbox" },
    {
      key: "hairTreatments",
      label: "Hair treatments (keratin, deep conditioning, etc.)",
      type: "checkbox"
    },
    { key: "extensions", label: "Hair extensions", type: "checkbox" },
    { key: "stylingBlowDry", label: "Styling & blow drying", type: "checkbox" },
    { key: "bridalEventStyling", label: "Bridal & event styling", type: "checkbox" },
    { key: "ownEquipment", label: "Own professional equipment", type: "checkbox" },
    { key: "mobileService", label: "Mobile / on-site service available", type: "checkbox" },
    { key: "appointmentScheduling", label: "Appointment scheduling experience", type: "checkbox" },
    { key: "posExperience", label: "POS / cash handling experience", type: "checkbox" },
    { key: "yearsExperience", label: "Years experience", type: "number" }
  ],
  Barber: [
    {
      key: "clientTypes",
      label: "Client types served",
      type: "multiselect",
      options: ["Men", "Women", "Children"]
    },
    { key: "hairCutting", label: "Hair cutting & trimming", type: "checkbox" },
    { key: "beardTrimming", label: "Beard trimming", type: "checkbox" },
    { key: "fadeCuts", label: "Fade cuts & taper fades", type: "checkbox" },
    { key: "skinFade", label: "Skin / bald fades", type: "checkbox" },
    { key: "beardGrooming", label: "Beard shaping & grooming", type: "checkbox" },
    { key: "hotTowelShave", label: "Hot towel shaves", type: "checkbox" },
    { key: "razorWork", label: "Straight razor & razor techniques", type: "checkbox" },
    { key: "hairColoring", label: "Hair colouring", type: "checkbox" },
    { key: "ownEquipment", label: "Own professional clippers & equipment", type: "checkbox" },
    { key: "mobileService", label: "Mobile / on-site service available", type: "checkbox" },
    { key: "appointmentScheduling", label: "Appointment scheduling experience", type: "checkbox" },
    { key: "posExperience", label: "POS / cash handling experience", type: "checkbox" },
    { key: "yearsExperience", label: "Years experience", type: "number" }
  ],
  "Hair Stylist/Barber": [
    {
      key: "clientTypes",
      label: "Client types served",
      type: "multiselect",
      options: ["Men", "Women", "Children"]
    },
    { key: "hairCutting", label: "Hair cutting & trimming", type: "checkbox" },
    { key: "fadeCuts", label: "Fade cuts & taper fades", type: "checkbox" },
    { key: "skinFade", label: "Skin / bald fades", type: "checkbox" },
    { key: "beardGrooming", label: "Beard shaping & grooming", type: "checkbox" },
    { key: "hotTowelShave", label: "Hot towel shaves", type: "checkbox" },
    { key: "hairColoring", label: "Hair colouring & highlights", type: "checkbox" },
    { key: "balayage", label: "Balayage & ombré", type: "checkbox" },
    {
      key: "hairTreatments",
      label: "Hair treatments (keratin, deep conditioning, etc.)",
      type: "checkbox"
    },
    { key: "extensions", label: "Hair extensions", type: "checkbox" },
    { key: "stylingBlowDry", label: "Styling & blow drying", type: "checkbox" },
    { key: "bridalEventStyling", label: "Bridal & event styling", type: "checkbox" },
    { key: "ownEquipment", label: "Own professional equipment", type: "checkbox" },
    { key: "mobileService", label: "Mobile / on-site service available", type: "checkbox" },
    { key: "appointmentScheduling", label: "Appointment scheduling experience", type: "checkbox" },
    { key: "posExperience", label: "POS / cash handling experience", type: "checkbox" },
    { key: "yearsExperience", label: "Years experience", type: "number" }
  ],
  "Makeup Artist": [
    { key: "bridalMakeup", label: "Bridal makeup", type: "checkbox" },
    {
      key: "specialOccasionMakeup",
      label: "Special occasion makeup (events, matric dances, birthdays)",
      type: "checkbox"
    },
    { key: "glamMakeup", label: "Full glam makeup", type: "checkbox" },
    { key: "naturalMakeup", label: "Natural / everyday makeup", type: "checkbox" },
    { key: "airbrushing", label: "Airbrush makeup", type: "checkbox" },
    { key: "editorialFashion", label: "Editorial & fashion makeup", type: "checkbox" },
    { key: "tvFilmMakeup", label: "TV & film makeup", type: "checkbox" },
    { key: "sfxMakeup", label: "SFX / special effects makeup", type: "checkbox" },
    { key: "lashApplication", label: "Lash application", type: "checkbox" },
    { key: "skinPrep", label: "Skin preparation & priming", type: "checkbox" },
    { key: "colourMatching", label: "Skin tone & colour matching", type: "checkbox" },
    {
      key: "productBrands",
      label: "Product brands used",
      type: "multiselect",
      options: [
        "MAC Cosmetics",
        "Fenty Beauty",
        "Estée Lauder",
        "Maybelline",
        "NYX",
        "Charlotte Tilbury",
        "NARS",
        "Benefit",
        "Other"
      ]
    },
    { key: "mobileService", label: "Mobile / on-site service available", type: "checkbox" },
    { key: "ownKit", label: "Own professional makeup kit", type: "checkbox" },
    { key: "portfolioAvailable", label: "Portfolio / lookbook available", type: "checkbox" },
    { key: "yearsExperience", label: "Years experience", type: "number" }
  ]
};

export function getGeneralCapabilityFields(occupationName: string): CapabilityField[] {
  return GENERAL_CAPABILITY_CONFIG[occupationName] ?? DEFAULT_GENERAL_CAPABILITY_FIELDS;
}

export function toOccupationSlug(occupationName: string): string {
  return occupationName.toLowerCase().replace(/[\s/]+/g, "-");
}
