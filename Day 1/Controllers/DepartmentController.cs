using AutoMapper;
using Day_1.DTOs;
using Day_1.Errors;
using Day_1.Interfaces;
using Day_1.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Day_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DepartmentController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        //private readonly IDepartmentInterface _departmentRepo;

        private readonly IMapper _mapper;

        public DepartmentController(/*IDepartmentInterface departmentRepo*/IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            //_departmentRepo = departmentRepo;
            _mapper = mapper;
        }

        [HttpGet]
        public ActionResult<List<DepartmentWithStdNamesAndCountDTO>> GetAll()
        {
            var departments = _unitOfWork.DepartmentRepo.GetDepartmentsWithStudentsAsync();
            var result = _mapper.Map<List<DepartmentWithStdNamesAndCountDTO>>(departments);
            return result;
        }
        [HttpGet("{id:int}")]
        public IActionResult GetById(int id)
        {
            var department = _unitOfWork.DepartmentRepo.GetByIdAsync(id);
            if (department == null)
                return NotFound(new ApiResponse(404));
            var result = _mapper.Map<DepartmentWithStdNamesAndCountDTO>(department);
            return Ok(result);
        }
        [HttpPost]
        public ActionResult<DepartmentWithStdNamesAndCountDTO> Add(DepartmentDto dto)
        {
            var department = _mapper.Map<Department>(dto);
            _unitOfWork.DepartmentRepo.AddAsync(department);
            var result = _mapper.Map<DepartmentWithStdNamesAndCountDTO>(department);
            return Ok(result);
        }
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, DepartmentDto dto)
        {
            var existingDepartment = await _unitOfWork
                .DepartmentRepo
                .GetByIdAsync(id);

            if (existingDepartment == null)
                return NotFound(new ApiResponse(404));

            _mapper.Map(dto, existingDepartment);

            await _unitOfWork.DepartmentRepo.UpdateAsync(existingDepartment);

            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var existingDepartment = await _unitOfWork
                .DepartmentRepo
                .GetByIdAsync(id);

            if (existingDepartment == null)
                return NotFound(new ApiResponse(404));

            await _unitOfWork.DepartmentRepo.DeleteAsync(existingDepartment);

            return NoContent();
        }
    }
}