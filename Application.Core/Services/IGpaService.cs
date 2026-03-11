using Application.Core.Models;
using System;
using System.Threading.Tasks;

namespace Application.Core.Services
{
    public interface IGpaService
    {
        Task<GpaResult> ComputeAsync(Student student, Action<int, string> onProgress);
    }
}
