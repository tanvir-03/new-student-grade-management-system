using Application.Core.Models;
using System;

namespace Application.Core.Services
{
    public interface IGpaAdapter
    {
        GpaResult ComputeGpa(Student student, Action<int, string> onProgress);
    }
}
