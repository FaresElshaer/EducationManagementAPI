
using EducationManagementAPIs.Data;
using EducationManagementAPIs.Repositories.CourseRegistrationRespositories;
using EducationManagementAPIs.Repositories.CourseRespositories;
using EducationManagementAPIs.Repositories.StudentRepositories;
using EducationManagementAPIs.Repositories.TeacherRepositories;

namespace EducationManagementAPIs.Repositories.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;

        public IStudentRepository Students { get; }
        public ICourseRepository Courses { get; }
        public ICourseRegistrationRepository CoursesRegistration { get; }
        public ITeacherRepository Teachers { get; }

        public UnitOfWork(
            ApplicationDbContext context,
            IStudentRepository studentRepository,
            ICourseRepository courseRepository,
            ICourseRegistrationRepository courseRegistrationRepository,
            ITeacherRepository teacherRepository)
        {
            _context = context;
            Students = studentRepository;
            Courses = courseRepository;
            CoursesRegistration = courseRegistrationRepository;
            Teachers = teacherRepository;
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
