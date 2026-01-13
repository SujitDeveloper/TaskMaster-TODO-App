using ResignationAPI.Models;
using System.Net;

namespace ResignationAPI.Services.Email
{
    public class EmailTemplateFactory : IEmailTemplateFactory
    {
        public string BuildManagerApprovalEmail(ResignationRequest request, string approveUrl, string rejectUrl)
        {
            return BuildApprovalEmail(
                title: "MSI Resignation Approval Required",
                greeting: $"Hello {Html(request.ManagerName)},",
                intro: $"A resignation request from {Html(request.EmployeeName)} (Employee ID: {Html(request.EmployeeId)}) requires your approval.",
                request: request,
                approveUrl: approveUrl,
                rejectUrl: rejectUrl);
        }

        public string BuildHrApprovalEmail(ResignationRequest request, string approveUrl, string rejectUrl)
        {
            return BuildApprovalEmail(
                title: "MSI HR Resignation Approval Required",
                greeting: "Hello HR Team,",
                intro: $"A resignation request from {Html(request.EmployeeName)} (Employee ID: {Html(request.EmployeeId)}) is awaiting HR review.",
                request: request,
                approveUrl: approveUrl,
                rejectUrl: rejectUrl);
        }

        public string BuildEmployeeUpdateEmail(ResignationRequest request, string title, string message)
        {
            return $@"<!doctype html>
<html>
<head>
  <meta charset=""utf-8"" />
  <meta name=""viewport"" content=""width=device-width, initial-scale=1"" />
  <title>{Html(title)}</title>
</head>
<body style=""font-family:Arial, Helvetica, sans-serif; color:#111;"">
  <div style=""max-width:640px;margin:0 auto;padding:16px;"">
    <h2 style=""margin:0 0 12px 0;"">{Html(title)}</h2>
    <p style=""margin:0 0 12px 0;"">{Html(message)}</p>
    <hr />
    <p style=""margin:12px 0 0 0;""><strong>Request ID:</strong> {request.Id}</p>
    <p style=""margin:0;""><strong>Status:</strong> {Html(request.Status)}</p>
    <p style=""margin:0;""><strong>Last working day:</strong> {request.LastWorkingDay:yyyy-MM-dd}</p>
    <p style=""margin:0;""><strong>Reason:</strong> {Html(request.Reason)}</p>
  </div>
</body>
</html>";
        }

        private static string BuildApprovalEmail(string title, string greeting, string intro, ResignationRequest request, string approveUrl, string rejectUrl)
        {
            return $@"<!doctype html>
<html>
<head>
  <meta charset=""utf-8"" />
  <meta name=""viewport"" content=""width=device-width, initial-scale=1"" />
  <title>{Html(title)}</title>
</head>
<body style=""font-family:Arial, Helvetica, sans-serif; color:#111;"">
  <div style=""max-width:640px;margin:0 auto;padding:16px;"">
    <h2 style=""margin:0 0 12px 0;"">{Html(title)}</h2>
    <p style=""margin:0 0 12px 0;"">{greeting}</p>
    <p style=""margin:0 0 12px 0;"">{intro}</p>

    <div style=""border:1px solid #ddd;border-radius:8px;padding:12px;margin:16px 0;"">
      <p style=""margin:0 0 6px 0;""><strong>Request ID:</strong> {request.Id}</p>
      <p style=""margin:0 0 6px 0;""><strong>Employee:</strong> {Html(request.EmployeeName)} ({Html(request.EmployeeId)})</p>
      <p style=""margin:0 0 6px 0;""><strong>Employee email:</strong> {Html(request.EmployeeEmail)}</p>
      <p style=""margin:0 0 6px 0;""><strong>Last working day:</strong> {request.LastWorkingDay:yyyy-MM-dd}</p>
      <p style=""margin:0;""><strong>Reason:</strong> {Html(request.Reason)}</p>
    </div>

    <div style=""margin:16px 0;"">
      <a href=""{approveUrl}"" style=""display:inline-block;padding:10px 14px;text-decoration:none;border-radius:6px;border:1px solid #0a7; color:#0a7;margin-right:8px;"">Approve</a>
      <a href=""{rejectUrl}"" style=""display:inline-block;padding:10px 14px;text-decoration:none;border-radius:6px;border:1px solid #b00; color:#b00;"">Reject</a>
    </div>

    <p style=""font-size:12px;color:#555;margin-top:24px;"">
      If the buttons do not work, copy and paste the following URLs into your browser:
      <br />Approve: {Html(approveUrl)}
      <br />Reject: {Html(rejectUrl)}
    </p>
  </div>
</body>
</html>";
        }

        private static string Html(string input) => WebUtility.HtmlEncode(input ?? string.Empty);
    }
}
