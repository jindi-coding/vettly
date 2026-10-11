import { baseApi } from "@/services/api/baseApi";
import type { ApiResponse } from "@/types/api";
import type { EmailLogEntry } from "@/features/admin/types/admin.types";

function normalizeEmailLogEntry(raw: Record<string, unknown>): EmailLogEntry {
  return {
    id: Number(raw.id ?? raw.Id ?? 0),
    recipientEmail: String(raw.recipientEmail ?? raw.RecipientEmail ?? ""),
    emailType: String(raw.emailType ?? raw.EmailType ?? ""),
    subject: String(raw.subject ?? raw.Subject ?? ""),
    success: Boolean(raw.success ?? raw.Success ?? false),
    errorMessage: (raw.errorMessage ?? raw.ErrorMessage) as string | undefined,
    sentAt: String(raw.sentAt ?? raw.SentAt ?? new Date().toISOString())
  };
}

function normalizeEmailLogList(
  response: ApiResponse<EmailLogEntry[]> | EmailLogEntry[]
): EmailLogEntry[] {
  const list = (
    response && typeof response === "object" && "data" in response
      ? (response as ApiResponse<EmailLogEntry[]>).data
      : response
  ) as unknown[];
  if (!Array.isArray(list)) return [];
  return list.map((item) => normalizeEmailLogEntry(item as Record<string, unknown>));
}

export const adminEmailLogApi = baseApi.injectEndpoints({
  endpoints: (builder) => ({
    getRecentEmailLogs: builder.query<EmailLogEntry[], void>({
      query: () => "/admin/email-logs",
      transformResponse: normalizeEmailLogList,
      providesTags: ["EmailLog"]
    })
  })
});

export const { useGetRecentEmailLogsQuery } = adminEmailLogApi;
