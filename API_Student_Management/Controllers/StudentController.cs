using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using API_Student_Management.DTOs;
using API_Student_Management.Models;
using API_Student_Management.Repositories;

namespace API_Student_Management.Contollers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentController : ControllerBase
    {
        private readonly IStudentRepository _repo;
        private readonly IMapper _mapper;
        public StudentController(IStudentRepository repo, IMapper mapper)
        {
            this._repo = repo;
            this._mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var students = await _repo.GetAll();
            return Ok(_mapper.Map<IEnumerable<StudentDto>>(students));
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var student = await _repo.GetById(id);

            if (student == null)
            {
                return NotFound();
            }

            return Ok(_mapper.Map<StudentDto>(student));
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentDto dto)
        {
            var student = _mapper.Map<Student>(dto);
            await _repo.Add(student);
            return Ok(student);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, CreateStudentDto dto)
        {
            var student = await _repo.GetById(id);
            if (student == null)
            {
                return NotFound();
            }
            _mapper.Map(dto, student);
            await _repo.Update(student);
            return Ok(student);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var student = await _repo.GetById(id);
            if (student == null)
            {
                return NotFound();
            }
            await _repo.Delete(id);
            return Ok();
        }
    }
}