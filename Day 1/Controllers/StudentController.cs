using AutoMapper;
using Day_1.DTOs;
using Day_1.Interfaces;
using Day_1.Model;
using Day_1.Repository;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Day_1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        //private readonly IStudentInterface _studentRepo;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public StudentController(/*IStudentInterface studentRepo*/ IUnitOfWork unitOfWork, IMapper mapper)
        {
            //_studentRepo = studentRepo;
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }
        [HttpGet]
        public async Task<ActionResult<List<StudentDTO>>> GetAll()
        {
            var students = await _unitOfWork.StudentRepo.GetAllAsync();
            var result = _mapper.Map<List<StudentDTO>>(students);

            return result;
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<StudentDTO>> GetById(int id)
        {
            var student = await _unitOfWork.StudentRepo.GetByIdAsync(id);
            if (student == null)
                return NotFound();

            var result = _mapper.Map<StudentDTO>(student);
            return result;
        }

        [HttpGet("{name}")]
        public async Task<ActionResult<StudentDTO>> GetByName(string name)
        {
            var student = await _unitOfWork.StudentRepo.GetByNameAsync(name);
            if (student == null)
                return NotFound();

            var result = _mapper.Map<StudentDTO>(student);
            return result;
        }

        [HttpPost]
        public async Task<ActionResult<StudentDTO>> Add(StudentDTO dto)
        {
            var student = _mapper.Map<Student>(dto);

            await _unitOfWork.StudentRepo.AddAsync(student);

            var result = _mapper.Map<StudentDTO>(student);

            return result;
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, StudentDTO dto)
        {
            var existingStudent = await _unitOfWork.StudentRepo.GetByIdAsync(id);
            if (existingStudent == null)
                return NotFound();

            _mapper.Map(dto, existingStudent);

            await _unitOfWork.StudentRepo.UpdateAsync(existingStudent);
            return NoContent();

        }

        [HttpDelete("{id:int}")]
        public async Task<ActionResult> Delete(int id)
        {
            var student = await _unitOfWork.StudentRepo.GetByIdAsync(id);
            if (student == null)
                return NotFound();

            await _unitOfWork.StudentRepo.DeleteAsync(student);
            return NoContent();
        }
    }
}
