using Application.DTOs;
using Application.UseCases.Patients.Commands;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces.IHandlers
{
    public interface IUpdatePatientsPointsByUserIdsCommandHandler
    {
        Task<List<PatientPointsResponse>> Handle(UpdatePatientsPointsByUserIdsCommand command);
    }
}
