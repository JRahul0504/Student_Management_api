using API_Student_Management.DTOs;
using FluentValidation;

namespace API_Student_Management.Validators
{
    public class StudentValidator : AbstractValidator<CreateStudentDto>
    {
        public StudentValidator()
        {
            RuleFor(s => s.Name)
                .NotEmpty().WithMessage("Name is required.")
                .MaximumLength(100).WithMessage("Name cannot exceed 100 characters.");
            RuleFor(s => s.Email)
                .NotEmpty().WithMessage("Email is required.")
                .EmailAddress().WithMessage("Invalid email format.");
            RuleFor(s => s.Age)
                .GreaterThan(0).WithMessage("Age must be greater than 0.");
            RuleFor(s => s.Course)
                .NotEmpty().WithMessage("Course is required.")
                .MaximumLength(50).WithMessage("Course cannot exceed 50 characters.");
            RuleFor(s => s.CreatedDate)
                .LessThanOrEqualTo(DateTime.UtcNow).WithMessage("Created date cannot be in the future.");
        }
    }
}
