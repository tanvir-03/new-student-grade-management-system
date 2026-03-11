using Application.Core.Services;

namespace Application.Core
{
    public static class ServiceFactory
    {
        private static IStudentService _studentService;
        private static IGpaService _gpaService;
        private static IGpaAdapter _gpaAdapter;

        public static void Initialize()
        {
            _gpaAdapter = new StandardGpaAdapter();
            _gpaService = new GpaService(_gpaAdapter);
            _studentService = new StudentService();
        }

        public static IStudentService GetStudentService()
        {
            if (_studentService == null)
            {
                Initialize();
            }
            return _studentService;
        }

        public static IGpaService GetGpaService()
        {
            if (_gpaService == null)
            {
                Initialize();
            }
            return _gpaService;
        }

        public static IGpaAdapter GetGpaAdapter()
        {
            if (_gpaAdapter == null)
            {
                Initialize();
            }
            return _gpaAdapter;
        }

        public static void SetStudentService(IStudentService service)
        {
            _studentService = service;
        }

        public static void SetGpaService(IGpaService service)
        {
            _gpaService = service;
        }

        public static void Reset()
        {
            _studentService = null;
            _gpaService = null;
            _gpaAdapter = null;
        }
    }
}
