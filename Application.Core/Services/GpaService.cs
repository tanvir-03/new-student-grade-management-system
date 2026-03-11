using Application.Core.Models;
using System;
using System.Threading.Tasks;

namespace Application.Core.Services
{
    public class GpaService : IGpaService
    {
        private readonly IGpaAdapter _gpaAdapter;

        public GpaService(IGpaAdapter gpaAdapter)
        {
            _gpaAdapter = gpaAdapter ?? throw new ArgumentNullException(nameof(gpaAdapter));
        }

        public Task<GpaResult> ComputeAsync(Student student, Action<int, string> onProgress)
        {
            return Task.Run(() =>
            {
                return _gpaAdapter.ComputeGpa(student, onProgress);
            });
        }
    }
}
