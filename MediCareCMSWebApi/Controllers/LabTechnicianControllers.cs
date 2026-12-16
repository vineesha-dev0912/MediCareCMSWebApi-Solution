using MediCareCMSWebApi.Models;
using MediCareCMSWebApi.Service;
using MediCareCMSWebApi.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static MediCareCMSWebApi.ViewModel.LabTechnicianViewModels;

namespace MediCareCMSWebApi.Controllers
{
    [Route("api/LabTechnician")]
    [Microsoft.AspNetCore.Authorization.Authorize]
    [ApiController]
    public class LabTechnicianControllers : ControllerBase
    {
        private readonly ILabTechnicianService _labService;

        public LabTechnicianControllers(ILabTechnicianService labService)
        {
            _labService = labService;
        }

        #region Add Lab Test
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "LabTechnician,Admin")]
        [HttpPost("add-lab-test")]
        public async Task<IActionResult> AddLabTest([FromBody] AddLabTestViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var labId = await _labService.AddLabTestAsync(model);
            return Ok(new { LabId = labId, Message = "Lab test added successfully" });
        }
        #endregion

        #region View All Lab Tests
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "LabTechnician,Doctor,Admin")]
        [HttpGet("all-lab-tests")]
        public async Task<IActionResult> GetAllLabTests([FromQuery] ViewAllLabTestsViewModel model)
        {
            var tests = await _labService.GetAllLabTestsAsync(model);
            return Ok(tests);
        }
        #endregion

        #region Get Lab Test By Id
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "LabTechnician,Admin")]
        [HttpGet("labtest/{id}")]
        public async Task<IActionResult> GetLabTestById(int id)
        {
            var labTest = await _labService.GetLabTestByIdAsync(id);
            if (labTest == null)
                return NotFound();

            return Ok(labTest);
        }
        #endregion
        #region Get Lab Test By Id
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "LabTechnician,Admin")]
        [HttpGet("labBill/{id}")]
        public async Task<IActionResult> GetBillById(int id)
        {
            var labBill = await _labService.GetBillByIdAsync(id);
            if (labBill == null)
                return NotFound();

            return Ok(labBill);
        }
        #endregion

        #region Assign Lab Test to Patient
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "LabTechnician,Admin")]
        [HttpPost("assign-lab-test")]
        public async Task<IActionResult> AssignLabTest([FromBody] AssignLabTestViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _labService.AssignLabTestAsync(model);
            return Ok(new { Message = "Lab test assigned successfully" });
        }
        #endregion

        #region View Patient Lab History
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "LabTechnician,Admin")]
        [HttpGet("patient-lab-history/{patientId}")]
        public async Task<IActionResult> GetPatientLabHistory(int patientId)
        {
            var history = await _labService.GetPatientLabHistoryAsync(patientId);
            return Ok(history);
        }
        #endregion

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "LabTechnician,Admin")]
        [HttpPost("generate-lab-bill")]
        public async Task<IActionResult> GenerateLabBill([FromBody] LabBillViewModel billModel)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            LabBill createdBill = await _labService.GenerateLabBillAsync(billModel);

            return Ok(createdBill);
        }


        #region View All Prescribed Lab Tests
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "LabTechnician,Admin")]
        [HttpGet("alllabtests")]
        public async Task<IActionResult> GetAllPrescribedLabTests()
        {
            var tests = await _labService.GetAllPrescribedLabTestsAsync();
            return Ok(tests);
        }
        #endregion

        #region Update Test Result
        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "LabTechnician,Admin")]
        [HttpPut("update-test-result/{id}")]
        public async Task<IActionResult> UpdateTestResult(int id, [FromBody] UpdateTestResultViewModel model)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var success = await _labService.UpdateTestResultAsync(id, model);
            if (!success)
                return NotFound(new { Message = "Test result not found" });

            return Ok(new { Message = "Test result updated successfully" });
        }
        #endregion

        #region history

        [Microsoft.AspNetCore.Authorization.Authorize(Roles = "LabTechnician,Admin")]
        [HttpGet("history")]
        public async Task<IActionResult> GetTestResultHistory()
        {
            var history = await _labService.GetTestResultHistoryAsync();
            return Ok(history);
        }
        #endregion


    }
}

