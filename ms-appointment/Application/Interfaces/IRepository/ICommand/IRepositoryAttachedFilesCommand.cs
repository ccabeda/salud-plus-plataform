using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IRepository.ICommand
{
    public interface IRepositoryAttachedFilesCommand
    {
        public Task InsertFilesAsync(List<AttachedFile> files, CancellationToken ct);
    }
}
