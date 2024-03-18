using BuildingBlocks.Domain.Models.Response;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OMS.WMS.Questionnaire.Service.Command
{
    public record CreateQuestionResponsesBulkCommand(List<BuildingBlocks.Domain.Models.QuestionResponseDto> model) : IRequest<OMSResponse> { }
}