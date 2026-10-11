export type ChapterId = "card" | "face" | "papers" | "mark";

export type Chapter = {
  id: ChapterId;
  index: number;
  /** Sentence case, two words at most. Read in the rail beside the dot. */
  label: string;
  /** Ids of the sections that belong to this act, in document order. */
  sections: string[];
  /** Fallback scroll range used until the document has been measured. */
  start: number;
  end: number;
};

/**
 * The four acts of the scroll. The point field behind the page holds one form
 * per act and morphs to the next as the first of its sections reaches
 * mid-viewport. The ranges here are only a fallback; `measureChapters` in
 * `lib/chapters.ts` replaces them with where the sections actually sit.
 *
 * Adding, removing or reordering a home-page section means updating the
 * `sections` list here.
 */
export const chapters: Chapter[] = [
  { id: "card", index: 0, label: "Your ID", sections: ["top"], start: 0, end: 0.16 },
  { id: "face", index: 1, label: "Your face", sections: ["how-it-works"], start: 0.16, end: 0.5 },
  { id: "papers", index: 2, label: "Your papers", sections: ["how"], start: 0.5, end: 0.76 },
  { id: "mark", index: 3, label: "Verified", sections: ["pricing"], start: 0.76, end: 1 }
];

export const CHAPTER_COUNT = chapters.length;
