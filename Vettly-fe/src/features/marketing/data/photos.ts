/**
 * Every photograph on the public pages, with what it actually depicts.
 *
 * All fifteen are Unsplash, which permits commercial use with credit. The
 * `depicts` line is the subject gate: read it against the copy that sits
 * beside the image before moving a photo to a new placement. A photograph of
 * a courier under a sentence about plumbing is a page lying about itself.
 *
 * Credits are repeated in `CREDITS.md` at the repository root.
 */

export type PhotoId =
  | "driverWheel"
  | "portraitDriver"
  | "driverCandid"
  | "laundryWorker"
  | "careWorker"
  | "hospitalityWorker"
  | "electricianHands"
  | "electricianHardhat"
  | "courierParcels"
  | "gardenWorker"
  | "workerPortrait"
  | "wallPortrait"
  | "employerTailor"
  | "reviewerLoft"
  | "handshakeDesk";

export type Photo = {
  id: PhotoId;
  src: string;
  width: number;
  height: number;
  /** Alt text for the page. Short, factual. */
  alt: string;
  /** What is in the frame. For the subject gate, not for the page. */
  depicts: string;
  credit: { name: string; url: string; page: string };
};

const base = "/marketing/photos";

export const photos: Record<PhotoId, Photo> = {
  driverWheel: {
    id: "driverWheel",
    src: `${base}/driver-wheel.jpg`,
    width: 1800,
    height: 1200,
    alt: "A taxi driver leaning out of the window of his red car, grinning at the camera",
    depicts:
      "Man in a light t-shirt leaning out of the driver's window of a red taxi, taxi light on the roof, wide open smile, traffic behind. Looking straight at the camera.",
    credit: {
      name: "Yanick Folly",
      url: "https://unsplash.com/@yanick_folly_229",
      page: "https://unsplash.com/photos/a-man-leaning-out-the-window-of-a-red-car-JDefCQhdlwg"
    }
  },
  portraitDriver: {
    id: "portraitDriver",
    src: `${base}/portrait-driver.jpg`,
    width: 1200,
    height: 1800,
    alt: "A man in a beanie and jacket with a backpack, smiling warmly at the camera",
    depicts:
      "Head-and-shoulders portrait, straight to camera, soft daylight, pale stone wall behind, backpack strap on one shoulder. The face used on the example ID card and selfie.",
    credit: {
      name: "Brooke Balentine",
      url: "https://unsplash.com/@brookebalentine",
      page: "https://unsplash.com/photos/a-smiling-man-wearing-a-beanie-and-jacket-zUY1aIz5vFY"
    }
  },
  driverCandid: {
    id: "driverCandid",
    src: `${base}/driver-candid.jpg`,
    width: 1800,
    height: 1202,
    alt: "A man with locs driving, eyes on the road",
    depicts: "Man in a black shirt at the wheel, side-lit, looking down toward the road. Candid.",
    credit: {
      name: "Anthony McKissic",
      url: "https://unsplash.com/@anthonymckissic42",
      page: "https://unsplash.com/photos/a-man-with-dreadlocks-sitting-in-a-car-nfpxvbyzrEI"
    }
  },
  laundryWorker: {
    id: "laundryWorker",
    src: `${base}/laundry-worker.jpg`,
    width: 1800,
    height: 1200,
    alt: "A laundry worker in a blue uniform folding towels at a long table",
    depicts:
      "Woman in a light-blue work shirt folding dark towels in a laundry hall, blue trolleys behind. Smiling at the camera.",
    credit: {
      name: "EqualStock",
      url: "https://unsplash.com/@equalstock",
      page: "https://unsplash.com/photos/woman-folding-laundry-and-smiling-at-the-camera-qhzS5m0LQno"
    }
  },
  careWorker: {
    id: "careWorker",
    src: `${base}/care-worker.jpg`,
    width: 1800,
    height: 1200,
    alt: "A care worker in orange scrubs outdoors, a colleague out of focus behind her",
    depicts:
      "Woman in orange scrubs, hair tied back, soft daylight, hills behind. A man in orange stands out of focus to the left.",
    credit: {
      name: "Asso Myron",
      url: "https://unsplash.com/@assomyron",
      page: "https://unsplash.com/photos/a-woman-in-a-yellow-shirt-standing-next-to-a-man-J1MXkmGjdb8"
    }
  },
  hospitalityWorker: {
    id: "hospitalityWorker",
    src: `${base}/hospitality-worker.jpg`,
    width: 1800,
    height: 1235,
    alt: "A hospitality worker in a white shirt, bow tie and brown apron",
    depicts:
      "Woman in a white shirt, brown bow tie and apron against a dark wall, single warm light from the left.",
    credit: {
      name: "Steven Cleghorn",
      url: "https://unsplash.com/@buliamti",
      page: "https://unsplash.com/photos/woman-wearing-brown-apron-psomVjxL29Y"
    }
  },
  electricianHands: {
    id: "electricianHands",
    src: `${base}/electrician-hands.jpg`,
    width: 1800,
    height: 1350,
    alt: "Gloved hands testing a distribution board with a probe",
    depicts:
      "Close-up of black insulated gloves holding an orange test probe against a row of contactors, coloured wiring below.",
    credit: {
      name: "Toolmash Expo",
      url: "https://unsplash.com/@toolmash",
      page: "https://unsplash.com/photos/electrician-testing-electrical-panel-with-multimeter-PkHf7BUWbtk"
    }
  },
  electricianHardhat: {
    id: "electricianHardhat",
    src: `${base}/electrician-hardhat.jpg`,
    width: 1800,
    height: 1202,
    alt: "An electrician in a yellow hard hat wiring a wall box",
    depicts:
      "Man in a plaid shirt, yellow hard hat and yellow gloves, reaching up to a small grey wall box on a green-grey wall.",
    credit: {
      name: "Emmanuel Ikwuegbu",
      url: "https://unsplash.com/@emmages",
      page: "https://unsplash.com/photos/man-in-brown-and-white-plaid-dress-shirt-and-yellow-hard-hat-holding-black-and-orange--0-kl1BjvFc"
    }
  },
  courierParcels: {
    id: "courierParcels",
    src: `${base}/courier-parcels.jpg`,
    width: 1800,
    height: 1200,
    alt: "A courier in a brown uniform carrying parcels down a city street",
    depicts:
      "Man in a brown delivery uniform, seen from behind, carrying two boxes past parked cars on a tree-lined street.",
    credit: {
      name: "Maarten van den Heuvel",
      url: "https://unsplash.com/@mvdheuvel",
      page: "https://unsplash.com/photos/man-in-brown-jacket-beside-car-KSQgzzn3dW0"
    }
  },
  gardenWorker: {
    id: "gardenWorker",
    src: `${base}/garden-worker.jpg`,
    width: 1800,
    height: 1160,
    alt: "A garden worker in blue overalls and red gloves digging a vegetable bed",
    depicts:
      "Man in blue overalls with reflective strips, cap and red gloves, bent over a spade in a green vegetable bed, wheelbarrow behind. South Africa.",
    credit: {
      name: "Nel Ranoko",
      url: "https://unsplash.com/@nel_ranoko",
      page: "https://unsplash.com/photos/man-grabbing-a-green-grass-wearing-pair-of-red-garden-gloves-CXKk4zU7anE"
    }
  },
  workerPortrait: {
    id: "workerPortrait",
    src: `${base}/worker-portrait.jpg`,
    width: 1800,
    height: 1201,
    alt: "An older worker in a knit cap and blue work shirt, arms folded on a table",
    depicts:
      "Head-and-shoulders portrait of an older man in a grey beanie and paint-marked blue shirt, arms resting on a wooden table, looking straight at the camera.",
    credit: {
      name: "Clive Thibela",
      url: "https://unsplash.com/@_clvrt",
      page: "https://unsplash.com/photos/man-wearing-black-knit-cap-LtbiJTFZA0o"
    }
  },
  wallPortrait: {
    id: "wallPortrait",
    src: `${base}/wall-portrait.jpg`,
    width: 1800,
    height: 1329,
    alt: "A man with a greying beard against an orange plaster wall",
    depicts:
      "Straight-on portrait of a man in a blue collared shirt against a rough orange wall, hard daylight.",
    credit: {
      name: "Nel Ranoko",
      url: "https://unsplash.com/@nel_ranoko",
      page: "https://unsplash.com/photos/mens-blue-and-white-collared-top-oGVOjOztx1k"
    }
  },
  employerTailor: {
    id: "employerTailor",
    src: `${base}/employer-tailor.jpg`,
    width: 1800,
    height: 1013,
    alt: "A small business owner at a laptop in her tailoring studio",
    depicts:
      "Woman with a tape measure round her neck at a laptop, coffee in hand, sketches pinned to the wall and garments on a rail behind.",
    credit: {
      name: "Vitaly Gariev",
      url: "https://unsplash.com/@silverkblack",
      page: "https://unsplash.com/photos/fashion-designer-working-on-her-laptop-and-sipping-coffee-1jQRJt15JFw"
    }
  },
  reviewerLoft: {
    id: "reviewerLoft",
    src: `${base}/reviewer-loft.jpg`,
    width: 1800,
    height: 1202,
    alt: "A reviewer reading at a table with a tablet and a stack of files",
    depicts:
      "Woman with curly hair leaning on one hand at a large table, tablet open, rolled drawings and a stack of documents beside her, loft windows behind.",
    credit: {
      name: "Surface",
      url: "https://unsplash.com/@surface",
      page: "https://unsplash.com/photos/a-woman-sitting-at-a-table-with-a-laptop-RldVR28Vvqw"
    }
  },
  handshakeDesk: {
    id: "handshakeDesk",
    src: `${base}/handshake-desk.jpg`,
    width: 1800,
    height: 1013,
    alt: "Two men shaking hands across a desk after agreeing a job",
    depicts:
      "Two men in shirts and ties shaking hands across a desk with a laptop and coffee cup, office glass behind.",
    credit: {
      name: "Vitaly Gariev",
      url: "https://unsplash.com/@silverkblack",
      page: "https://unsplash.com/photos/two-businessmen-shaking-hands-across-a-table-lZXX-QVdyXY"
    }
  }
};

export const photoList: Photo[] = Object.values(photos);
