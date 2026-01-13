using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ResignationAPI.Dtos;
using ResignationAPI.Models;
using ResignationAPI.Repositories;
using ResignationAPI.Services.Email;
using ResignationAPI.Services.Portal;
using ResignationAPI.Services.Security;
using System.Net;

namespace ResignationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResignationController : ControllerBase
    {
        private readonly IResignationRepository _repository;
        private readonly ILogger<ResignationController> _logger;
        private readonly IEmailService _email;
        private readonly IEmailTemplateFactory _templates;
        private readonly PortalSettings _portal;
        private readonly EmailSettings _emailSettings;
        private readonly ITokenService _tokenService;

        public ResignationController(
            IResignationRepository repository,
            ILogger<ResignationController> logger,
            IEmailService email,
            IEmailTemplateFactory templates,
            IOptions<PortalSettings> portal,
            IOptions<EmailSettings> emailSettings,
            ITokenService tokenService)
        {
            _repository = repository;
            _logger = logger;
            _email = email;
            _templates = templates;
            _portal = portal.Value;
            _emailSettings = emailSettings.Value;
            _tokenService = tokenService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<ResignationRequest>>> GetAll()
        {
            try
            {
                var requests = await _repository.GetAllAsync();
                return Ok(requests.Select(Sanitize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all resignation requests");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving resignation requests");
            }
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ResignationRequest>> GetById(int id)
        {
            try
            {
                var request = await _repository.GetByIdAsync(id);
                if (request == null)
                    return NotFound();

                return Ok(Sanitize(request));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting resignation request by id: {Id}", id);
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving the resignation request");
            }
        }

        [HttpGet("employee/{employeeId}")]
        public async Task<ActionResult<IEnumerable<ResignationRequest>>> GetByEmployeeId(string employeeId)
        {
            try
            {
                var requests = await _repository.GetByEmployeeIdAsync(employeeId);
                return Ok(requests.Select(Sanitize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting resignation requests for employee: {EmployeeId}", employeeId);
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving resignation requests");
            }
        }

        [HttpGet("status/{status}")]
        public async Task<ActionResult<IEnumerable<ResignationRequest>>> GetByStatus(string status)
        {
            try
            {
                var requests = await _repository.GetByStatusAsync(status);
                return Ok(requests.Select(Sanitize));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting resignation requests by status: {Status}", status);
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving resignation requests");
            }
        }

        [HttpPost]
        public async Task<ActionResult<ResignationRequest>> Create(ResignationCreateDto dto, CancellationToken ct)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var nowUtc = DateTime.UtcNow;
                var managerToken = _tokenService.GenerateToken();

                var request = new ResignationRequest
                {
                    EmployeeId = dto.EmployeeId,
                    EmployeeName = dto.EmployeeName,
                    EmployeeEmail = dto.EmployeeEmail,
                    ManagerName = dto.ManagerName,
                    ManagerEmail = dto.ManagerEmail,
                    RequestDate = nowUtc,
                    LastWorkingDay = dto.LastWorkingDay,
                    Reason = dto.Reason,
                    Status = WorkflowStatuses.PendingManager,
                    ManagerApprovalToken = managerToken,
                    ManagerTokenExpiresAt = nowUtc.AddDays(7),
                    CreatedAt = nowUtc,
                    UpdatedAt = nowUtc
                };

                var createdRequest = await _repository.CreateAsync(request);

                // Email manager
                var approveUrl = BuildPortalApprovalUrl(createdRequest.Id, managerToken, role: "manager", decision: "approve");
                var rejectUrl = BuildPortalApprovalUrl(createdRequest.Id, managerToken, role: "manager", decision: "reject");

                await _email.SendAsync(
                    toEmail: createdRequest.ManagerEmail,
                    subject: "MSI Resignation Approval Required",
                    htmlBody: _templates.BuildManagerApprovalEmail(createdRequest, approveUrl, rejectUrl),
                    ct: ct);

                return CreatedAtAction(nameof(GetById), new { id = createdRequest.Id }, Sanitize(createdRequest));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating resignation request");
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while creating the resignation request");
            }
        }

        [HttpPut("{id:int}")]
        public async Task<ActionResult<ResignationRequest>> Update(int id, ResignationCreateDto dto)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var existingRequest = await _repository.GetByIdAsync(id);
                if (existingRequest == null)
                    return NotFound();

                if (existingRequest.Status != WorkflowStatuses.PendingManager)
                    return Conflict("Only requests in PendingManager can be edited by the employee.");

                // Allowed edits before approvals
                existingRequest.LastWorkingDay = dto.LastWorkingDay;
                existingRequest.Reason = dto.Reason;
                existingRequest.UpdatedAt = DateTime.UtcNow;

                var updated = await _repository.UpdateAsync(existingRequest);
                return Ok(Sanitize(updated));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating resignation request: {Id}", id);
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while updating the resignation request");
            }
        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            try
            {
                var result = await _repository.DeleteAsync(id);
                if (!result)
                    return NotFound();

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting resignation request: {Id}", id);
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while deleting the resignation request");
            }
        }

        [HttpGet("{id:int}/approvals")]
        public async Task<ActionResult<IReadOnlyList<ResignationApproval>>> GetApprovals(int id)
        {
            try
            {
                var approvals = await _repository.GetApprovalsAsync(id);
                return Ok(approvals);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting approvals for resignation request: {Id}", id);
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while retrieving approval history");
            }
        }

        [HttpPost("{id:int}/manager/approve")]
        public async Task<ActionResult<ResignationRequest>> ManagerApprove(int id, ResignationDecisionDto dto, CancellationToken ct)
            => await ManagerDecision(id, dto, approved: true, ct);

        [HttpPost("{id:int}/manager/reject")]
        public async Task<ActionResult<ResignationRequest>> ManagerReject(int id, ResignationDecisionDto dto, CancellationToken ct)
            => await ManagerDecision(id, dto, approved: false, ct);

        [HttpPost("{id:int}/hr/approve")]
        public async Task<ActionResult<ResignationRequest>> HrApprove(int id, ResignationDecisionDto dto, CancellationToken ct)
            => await HrDecision(id, dto, approved: true, ct);

        [HttpPost("{id:int}/hr/reject")]
        public async Task<ActionResult<ResignationRequest>> HrReject(int id, ResignationDecisionDto dto, CancellationToken ct)
            => await HrDecision(id, dto, approved: false, ct);

        private async Task<ActionResult<ResignationRequest>> ManagerDecision(int id, ResignationDecisionDto dto, bool approved, CancellationToken ct)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var req = await _repository.GetByIdAsync(id);
                if (req == null)
                    return NotFound();

                if (req.Status != WorkflowStatuses.PendingManager)
                    return Conflict($"Request is not awaiting manager decision. Current status: {req.Status}");

                if (string.IsNullOrWhiteSpace(req.ManagerApprovalToken) || req.ManagerApprovalToken != dto.Token)
                    return Unauthorized("Invalid approval token");

                if (req.ManagerTokenExpiresAt.HasValue && DateTime.UtcNow > req.ManagerTokenExpiresAt.Value)
                    return Unauthorized("Approval token expired");

                req.ManagerComments = dto.Comments;
                if (!approved)
                {
                    req.Status = WorkflowStatuses.RejectedByManager;
                }
                else
                {
                    req.Status = WorkflowStatuses.PendingHR;
                    req.HrApprovalToken = _tokenService.GenerateToken();
                    req.HrTokenExpiresAt = DateTime.UtcNow.AddDays(7);
                }

                req.UpdatedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(req);

                await _repository.AddApprovalAsync(new ResignationApproval
                {
                    ResignationRequestId = req.Id,
                    ApproverRole = "Manager",
                    ApproverEmail = req.ManagerEmail,
                    Decision = approved ? "Approved" : "Rejected",
                    Comments = dto.Comments,
                    DecidedAt = DateTime.UtcNow
                });

                // Notify employee
                var employeeMessage = approved
                    ? "Your resignation request was approved by your manager and is now pending HR approval."
                    : "Your resignation request was rejected by your manager.";

                await _email.SendAsync(
                    req.EmployeeEmail,
                    subject: "MSI Resignation Request Update",
                    htmlBody: _templates.BuildEmployeeUpdateEmail(req, "Resignation Request Update", employeeMessage),
                    ct: ct);

                // Notify HR if manager approved
                if (approved && !string.IsNullOrWhiteSpace(_emailSettings.HrMailbox))
                {
                    var approveUrl = BuildPortalApprovalUrl(req.Id, req.HrApprovalToken!, role: "hr", decision: "approve");
                    var rejectUrl = BuildPortalApprovalUrl(req.Id, req.HrApprovalToken!, role: "hr", decision: "reject");
                    await _email.SendAsync(
                        _emailSettings.HrMailbox,
                        subject: "MSI HR Resignation Approval Required",
                        htmlBody: _templates.BuildHrApprovalEmail(req, approveUrl, rejectUrl),
                        ct: ct);
                }

                return Ok(Sanitize(req));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording manager decision for resignation request: {Id}", id);
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while recording manager decision");
            }
        }

        private async Task<ActionResult<ResignationRequest>> HrDecision(int id, ResignationDecisionDto dto, bool approved, CancellationToken ct)
        {
            try
            {
                if (!ModelState.IsValid)
                    return BadRequest(ModelState);

                var req = await _repository.GetByIdAsync(id);
                if (req == null)
                    return NotFound();

                if (req.Status != WorkflowStatuses.PendingHR)
                    return Conflict($"Request is not awaiting HR decision. Current status: {req.Status}");

                if (string.IsNullOrWhiteSpace(req.HrApprovalToken) || req.HrApprovalToken != dto.Token)
                    return Unauthorized("Invalid approval token");

                if (req.HrTokenExpiresAt.HasValue && DateTime.UtcNow > req.HrTokenExpiresAt.Value)
                    return Unauthorized("Approval token expired");

                req.HrComments = dto.Comments;
                req.Status = approved ? WorkflowStatuses.Approved : WorkflowStatuses.RejectedByHR;
                req.UpdatedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(req);

                await _repository.AddApprovalAsync(new ResignationApproval
                {
                    ResignationRequestId = req.Id,
                    ApproverRole = "HR",
                    ApproverEmail = _emailSettings.HrMailbox,
                    Decision = approved ? "Approved" : "Rejected",
                    Comments = dto.Comments,
                    DecidedAt = DateTime.UtcNow
                });

                var employeeMessage = approved
                    ? "Your resignation request has been approved by HR."
                    : "Your resignation request was rejected by HR.";

                await _email.SendAsync(req.EmployeeEmail, "MSI Resignation Request Final Decision",
                    _templates.BuildEmployeeUpdateEmail(req, "Resignation Request Final Decision", employeeMessage), ct);

                await _email.SendAsync(req.ManagerEmail, "MSI Resignation Request Final Decision",
                    _templates.BuildEmployeeUpdateEmail(req, "Resignation Request Final Decision", employeeMessage), ct);

                return Ok(Sanitize(req));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error recording HR decision for resignation request: {Id}", id);
                return StatusCode((int)HttpStatusCode.InternalServerError, "An error occurred while recording HR decision");
            }
        }

        private string BuildPortalApprovalUrl(int requestId, string token, string role, string decision)
        {
            var baseUrl = (_portal.FrontendBaseUrl ?? "").TrimEnd('/');
            if (string.IsNullOrWhiteSpace(baseUrl))
                baseUrl = "http://localhost:5173";

            return $"{baseUrl}/approval?role={Uri.EscapeDataString(role)}&decision={Uri.EscapeDataString(decision)}&requestId={requestId}&token={Uri.EscapeDataString(token)}";
        }

        private static ResignationRequest Sanitize(ResignationRequest req)
        {
            return new ResignationRequest
            {
                Id = req.Id,
                EmployeeId = req.EmployeeId,
                EmployeeName = req.EmployeeName,
                EmployeeEmail = req.EmployeeEmail,
                ManagerName = req.ManagerName,
                ManagerEmail = req.ManagerEmail,
                RequestDate = req.RequestDate,
                LastWorkingDay = req.LastWorkingDay,
                Reason = req.Reason,
                Status = req.Status,
                ManagerComments = req.ManagerComments,
                HrComments = req.HrComments,
                CreatedAt = req.CreatedAt,
                UpdatedAt = req.UpdatedAt
            };
        }
    }
}
