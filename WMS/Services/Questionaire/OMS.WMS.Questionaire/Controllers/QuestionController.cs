using BuildingBlocks.Domain.Entities;
using BuildingBlocks.Domain.Models;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Questionnaire.Service.Command;
using OMS.WMS.Questionnaire.Service.Handler.Person;
using OMS.WMS.Questionnaire.Service.Query;

namespace OMS.WMS.Questionnaire.Controllers
{
    public class QuestionController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IConfiguration _configuration;

        public QuestionController(
                        IMediator mediator,
                        IConfiguration configuration)
        {
            _mediator = mediator;
            _configuration = configuration;
        }        

        [HttpGet, Route("GetQuestionById/{questionId}")]
        public async Task<IActionResult> GetQuestionById(Guid questionId)
        {
            var response = await _mediator.Send(new GetQuestionByIdQuery(questionId));
            return StatusCode(response.ResponseCode, response);
        }

        [HttpGet, Route("GetQuestionsByQuestionnaireId/{questionnaireId}")]
        public async Task<IActionResult> GetQuestionsByQuestionnaireId(Guid questionnaireId)
        {
            var response = await _mediator.Send(new GetQuestionsByQuestionnaireIdQuery(questionnaireId));
            return StatusCode(response.ResponseCode, response);
        }


        [HttpGet, Route("GetQuestionResponsesByQuestionId/{questionId}")]
        public async Task<IActionResult> GetQuestionResponsesByQuestionId(Guid questionId)
        {
            var response = await _mediator.Send(new GetQuestionResponseQuery(questionId));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpPost, Route("CreateQuestion")]
        public async Task<IActionResult> CreateQuestion([FromBody]QuestionDto question)
        {
            var response = await _mediator.Send(new CreateQuestionQuery(question));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpPost, Route("CreateQuestionResponse")]
        public async Task<IActionResult> CreateQuestionResponse([FromBody] QuestionResponseDto questionResponse)
        {
            var response = await _mediator.Send(new CreateQuestionResponseCommand(questionResponse));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpPost, Route("CreateQuestionResponsesBulk")]
        public async Task<IActionResult> CreateQuestionResponses([FromBody] List<QuestionResponseDto> questionResponse)
        {
            var response = await _mediator.Send(new CreateQuestionResponsesBulkCommand(questionResponse));
            return StatusCode(response.ResponseCode, response);
        }

        [Produces("application/json")]
        [HttpPost, Route("GetQuestionResponsesByCreatedBy")]
        public async Task<IActionResult> GetQuestionResponsesByCreatedBy(Guid createdBy, Guid jobcardId)
        {
            var response = await _mediator.Send(new GetQuestionResponsesByCreatedByQuery(createdBy, jobcardId));
            return StatusCode(response.ResponseCode, response);
        }
    }
}
