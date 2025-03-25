using Azure.Core;
using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Questionnaire.Data.Requests;
using OMS.WMS.Questionnaire.Service.Command;
using OMS.WMS.Questionnaire.Service.Query;

namespace OMS.WMS.Questionaire.Controllers
{
    public class QuestionnaireController : ControllerBase
    {
        private readonly IMediator _mediator;        

        public QuestionnaireController(
                        IMediator mediator)
        {
            _mediator = mediator;            
        }

        [Produces("application/json")]
        [HttpPost, Route("CreateQuestionnaire")]
        public async Task<IActionResult> CreateQuestionnaire([FromBody]BuildingBlocks.Domain.Models.QuestionnaireDto model)
        {
            var response = await _mediator.Send(new Questionnaire.Service.Command.CreateQuestionnaireCommand(model));
            return StatusCode(response.ResponseCode, response);
        }


        //[Produces("application/json")]
        //[HttpPost, Route("CreatePerson")]
        //public async Task<IActionResult> CreatePerson(BuildingBlocks.Domain.Models.PersonDto model)
        //{
        //    throw new NotImplementedException();
        //}

        [HttpPost, Route("GetQuestionnaires")]
        public async Task<IActionResult> GetQuestionnaires([FromBody] GetQuestionnaireRequest request, CancellationToken token = default)
        {
            var response = await _mediator.Send(new GetAllQuestionnairesQuery(request.Pagination, request.Filter), token);
            return StatusCode(response.ResponseCode, response);
        }        

        [HttpGet, Route("GetQuestionnaireQuestions/{questionnaireId}")]
        public async Task<IActionResult> GetQuestionnaireQuestions(Guid questionnaireId)
        {
            var response = await _mediator.Send(new GetQuestionsByQuestionnaireIdQuery(questionnaireId));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpPatch]
        public async Task<IActionResult> UpdateQuestionnaire([FromBody]QuestionnaireDto model)
        {
            var response = await _mediator.Send(new UpdateQuestionnaireQuery(model));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpPost, Route("CreateQuestionnaireSection")]
        public async Task<IActionResult> CreateQuestionnaireSection([FromBody] QuestionSectionDto questionSection)
        {
            var response = await _mediator.Send(new CreateQuestionnaireSectionCommand(questionSection));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpGet, Route("GetQuestionnaireSections/{questionnaireId}")]
        public async Task<IActionResult> GetQuestionnaireSections(Guid questionnaireId)
        {
            var response = await _mediator.Send(new GetQuestionnaireSectionsQuery(questionnaireId));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpGet, Route("GetQuestionnairesByJobcardTypeId/{jobcardTypeId}")]
        public async Task<IActionResult> GetQuestionnairesByJobcardTypeId(int jobcardTypeId)
        {
            var response = await _mediator.Send(new GetQuestionnairesByJobcardTypeIdQuery(jobcardTypeId));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
