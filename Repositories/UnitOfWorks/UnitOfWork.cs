using ApiTutorials.Data;
using ApiTutorials.Repositories.AuthRepositories;
using ApiTutorials.Repositories.CourseRegistrationRespositories;
using ApiTutorials.Repositories.CourseRespositories;
using ApiTutorials.Repositories.StudentRepositories;
using ApiTutorials.Repositories.TeacherRepositories;

namespace ApiTutorials.Repositories.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        public IStudentRepository Students { get; private set; }
        public ICourseRepository Courses { get; private set; }
        public ICourseRegistrationRepository CoursesRegistration { get; private set; }
        public IAuthRepository AuthRepository { get; private set; }
        public ITeacherRepository Teachers { get; private set; }

        public UnitOfWork(ApplicationDbContext context,
            IStudentRepository studentRepository,
            ICourseRepository courseRepository,
            ICourseRegistrationRepository courseRegistrationRepository,
            IAuthRepository authRepository,
            ITeacherRepository teacherRepository
            )
        {
            _context = context;
            Students = studentRepository;
            Courses = courseRepository;
            CoursesRegistration = courseRegistrationRepository;
            AuthRepository = authRepository;
            Teachers = teacherRepository;
        }

        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
