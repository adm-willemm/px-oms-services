using Microsoft.AspNetCore.Mvc;
using OMS.WMS.Questionnaire.Data.Requests;

namespace OMS.WMS.Questionaire.Controllers
{
    public class QuestionnaireController : ControllerBase
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}

        public Task<IActionResult> GetQuestionnaire([FromBody] GetQuestionnaireRequest request, CancellationToken token = default)
        {
            return null;
        }
    }
}
