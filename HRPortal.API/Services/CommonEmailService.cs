using System;
using System.Net;
using System.Threading.Tasks;
using static HRPortal.API.Controllers.TravelMasterController;

namespace HRPortal.API.Services
{
    public class CommonEmailService
    {
        private readonly EmailService _emailService;

        public CommonEmailService(EmailService emailService)
        {
            _emailService = emailService;
        }

        // ==========================================
        // COMMON CLAIM APPROVAL EMAIL TEMPLATE
        // ==========================================

        public string BuildClaimApprovalEmailBody(
            string approverName,
            string employeeName,
            string employeeCode,
            string claimNo,
            string departmentName,
            string claimMonth,
            string totalAmount,
            string approvalLevel,
            string purpose,
            string approveUrl,
            string rejectUrl)
        {
            try
            {
                // HTML ENCODE
                string safeApproverName =
                    WebUtility.HtmlEncode(approverName ?? "");

                string safeEmployeeName =
                    WebUtility.HtmlEncode(employeeName ?? "");

                string safeEmployeeCode =
                    WebUtility.HtmlEncode(employeeCode ?? "");

                string safeClaimNo =
                    WebUtility.HtmlEncode(claimNo ?? "");

                string safeDepartmentName =
                    WebUtility.HtmlEncode(departmentName ?? "");

                string safePurpose =
                    WebUtility.HtmlEncode(purpose ?? "");

                string safeApproveUrl =
                    WebUtility.HtmlEncode(approveUrl ?? "");

                string safeRejectUrl =
                    WebUtility.HtmlEncode(rejectUrl ?? "");

                string safeClaimMonth =
                    WebUtility.HtmlEncode(claimMonth ?? "");

                string safeTotalAmount =
                    WebUtility.HtmlEncode(totalAmount ?? "");

                string safeApprovalLevel =
                    WebUtility.HtmlEncode(approvalLevel ?? "");

                // ==========================================
                // COMMON HTML TEMPLATE
                // ==========================================

                string body = $@"
<!DOCTYPE html>
<html>
<head>
<meta charset='UTF-8'>
<meta name='viewport' content='width=device-width, initial-scale=1.0'>
</head>

<body style='margin:0;padding:0;background-color:#f3f4f6;
font-family:Arial,Helvetica,sans-serif;color:#333333;'>

<table width='100%' cellpadding='0' cellspacing='0'
style='background-color:#f3f4f6;padding:30px 10px;'>

<tr>
<td align='center'>

<table width='600' cellpadding='0' cellspacing='0'
style='max-width:600px;width:100%;background-color:#ffffff;
border-radius:12px;overflow:hidden;'>

<!-- HEADER -->
<tr>
<td style='background-color:#17365d;padding:25px 30px;
text-align:center;color:#ffffff;'>

<h2 style='margin:0;font-size:23px;font-weight:bold;'>
Local Expense Claim
</h2>

<p style='margin:8px 0 0;font-size:14px;color:#dce6f1;'>
Approval Request
</p>

</td>
</tr>

<!-- CONTENT -->
<tr>
<td style='padding:30px;'>

<p style='font-size:15px;margin:0 0 18px;'>
Dear <b>{safeApproverName}</b>,
</p>

<p style='font-size:14px;line-height:1.7;margin:0 0 22px;'>
A new Local Expense Claim has been submitted and requires your approval.
Please review the details below.
</p>

<!-- EMPLOYEE DETAILS BOX -->
<table width='100%' cellpadding='0' cellspacing='0'
style='border:1px solid #dce3eb;border-radius:8px;
margin-bottom:20px;'>

<tr>
<td colspan='2'
style='background-color:#edf3fa;padding:13px 16px;
font-size:15px;font-weight:bold;color:#17365d;'>
Employee Details
</td>
</tr>

<tr>
<td style='padding:11px 16px;font-size:13px;
color:#666666;width:40%;border-bottom:1px solid #eeeeee;'>
Employee Name
</td>
<td style='padding:11px 16px;font-size:13px;
font-weight:bold;border-bottom:1px solid #eeeeee;'>
{safeEmployeeName}
</td>
</tr>

<tr>
<td style='padding:11px 16px;font-size:13px;
color:#666666;border-bottom:1px solid #eeeeee;'>
Employee Code
</td>
<td style='padding:11px 16px;font-size:13px;
font-weight:bold;border-bottom:1px solid #eeeeee;'>
{safeEmployeeCode}
</td>
</tr>

<tr>
<td style='padding:11px 16px;font-size:13px;
color:#666666;border-bottom:1px solid #eeeeee;'>
Claim Number
</td>
<td style='padding:11px 16px;font-size:13px;
font-weight:bold;border-bottom:1px solid #eeeeee;'>
{safeClaimNo}
</td>
</tr>

<tr>
<td style='padding:11px 16px;font-size:13px;color:#666666;'>
Department Name
</td>
<td style='padding:11px 16px;font-size:13px;font-weight:bold;'>
{safeDepartmentName}
</td>
</tr>

</table>

<!-- CLAIM DETAILS BOX -->
<table width='100%' cellpadding='0' cellspacing='0'
style='border:1px solid #dce3eb;border-radius:8px;
margin-bottom:20px;'>

<tr>
<td colspan='2'
style='background-color:#edf3fa;padding:13px 16px;
font-size:15px;font-weight:bold;color:#17365d;'>
Claim Details
</td>
</tr>

<tr>
<td style='padding:11px 16px;font-size:13px;
color:#666666;width:40%;border-bottom:1px solid #eeeeee;'>
Claim Type
</td>
<td style='padding:11px 16px;font-size:13px;
font-weight:bold;border-bottom:1px solid #eeeeee;'>
Local Expense Claim
</td>
</tr>

<tr>
<td style='padding:11px 16px;font-size:13px;
color:#666666;border-bottom:1px solid #eeeeee;'>
Claim Month
</td>
<td style='padding:11px 16px;font-size:13px;
font-weight:bold;border-bottom:1px solid #eeeeee;'>
{safeClaimMonth}
</td>
</tr>

<tr>
<td style='padding:11px 16px;font-size:13px;
color:#666666;border-bottom:1px solid #eeeeee;'>
Amount
</td>
<td style='padding:11px 16px;font-size:16px;
font-weight:bold;color:#17365d;border-bottom:1px solid #eeeeee;'>
₹{safeTotalAmount}
</td>
</tr>

<tr>
<td style='padding:11px 16px;font-size:13px;
color:#666666;border-bottom:1px solid #eeeeee;'>
Status
</td>
<td style='padding:11px 16px;font-size:13px;
font-weight:bold;color:#d97706;border-bottom:1px solid #eeeeee;'>
Pending Approval
</td>
</tr>

<tr>
<td style='padding:11px 16px;font-size:13px;
color:#666666;border-bottom:1px solid #eeeeee;'>
Approval Level
</td>
<td style='padding:11px 16px;font-size:13px;
font-weight:bold;border-bottom:1px solid #eeeeee;'>
{safeApprovalLevel}
</td>
</tr>

<tr>
<td style='padding:11px 16px;font-size:13px;color:#666666;'>
Purpose
</td>
<td style='padding:11px 16px;font-size:13px;font-weight:bold;'>
{safePurpose}
</td>
</tr>

</table>

<!-- ACTION MESSAGE -->
<p style='font-size:14px;line-height:1.6;text-align:center;
margin:25px 0 18px;'>
Please choose an action below:
</p>

<!-- APPROVE / REJECT BUTTONS -->
<table width='100%' cellpadding='0' cellspacing='0'>
<tr>
<td align='center'>

<a href='{safeApproveUrl}'
style='display:inline-block;background-color:#198754;
color:#ffffff;text-decoration:none;padding:13px 35px;
border-radius:6px;font-size:14px;font-weight:bold;
margin:5px;'>
APPROVE
</a>

<a href='{safeRejectUrl}'
style='display:inline-block;background-color:#dc3545;
color:#ffffff;text-decoration:none;padding:13px 35px;
border-radius:6px;font-size:14px;font-weight:bold;
margin:5px;'>
REJECT
</a>

</td>
</tr>
</table>

<p style='font-size:12px;color:#777777;line-height:1.6;
margin:25px 0 0;'>
If the buttons do not work, please contact your administrator.
</p>

</td>
</tr>

<!-- FOOTER -->
<tr>
<td style='background-color:#f5f7fa;padding:18px 30px;
text-align:center;border-top:1px solid #e5e7eb;'>

<p style='font-size:13px;color:#555555;margin:0;'>
Regards,<br/>
<b>Local Expense Claim Portal</b>
</p>

<p style='font-size:11px;color:#999999;margin:10px 0 0;'>
This is an automatically generated email. Please do not reply.
</p>

</td>
</tr>

</table>

</td>
</tr>
</table>

</body>
</html>
";

                return body;
            }
            catch (Exception)
            {
                throw;
            }
        }

        // ==========================================
        // COMMON EMAIL SENDING METHOD
        // ==========================================

        public async Task SendEmailAsync(
            string toEmail,
            string subject,
            string body)
        {
            try
            {
                await _emailService.SendEmailAsync(
                    toEmail,
                    subject,
                    body);
            }
            catch (Exception)
            {
                throw;
            }
        }
    }
}