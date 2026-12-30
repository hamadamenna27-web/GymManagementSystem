
using GymManagementSystem.Services.Interfaces;
using GymManagementSystem.ViweModels.Trainer;
using Microsoft.AspNetCore.Mvc;
#region TrainerController

//namespace GymManagementSystem.Configurations
//{
//    public class TrainerController : Controller
//    {
//        private readonly ITrainerService _trainerService;

//        public TrainerController(ITrainerService trainerService)
//        {
//            _trainerService = trainerService;
//        }

//        // GET: Trainer
//        public async Task<IActionResult> Index(CancellationToken ct)
//        {
//            var trainers = await _trainerService.GetAllAsync(ct);

//            return View(trainers);
//        }

//        // GET: Trainer/Create
//        [HttpGet]
//        public IActionResult Create()
//        {
//            return View();
//        }

//        // POST: Trainer/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(
//            TrainerViewModel model,
//            CancellationToken ct)
//        {
//            if (!ModelState.IsValid)
//                return View(model);

//            var result = await _trainerService.CreateTrainerAsync(model, ct);

//            if (!result)
//            {
//                ModelState.AddModelError("", "Email or Phone already exists.");
//                return View(model);
//            }

//            return RedirectToAction(nameof(Index));
//        }

//        // GET: Trainer/Details/5
//        [HttpGet]
//        public async Task<IActionResult> Details(int id, CancellationToken ct)
//        {
//            var trainer = await _trainerService.GetByIdAsync(id, ct);

//            if (trainer is null)
//                return NotFound();

//            return View(trainer);
//        }

//        // GET: Trainer/Edit/5
//        [HttpGet]
//        public async Task<IActionResult> Edit(int id, CancellationToken ct)
//        {
//            var trainer = await _trainerService.GetByIdAsync(id, ct);

//            if (trainer is null)
//                return NotFound();

//            return View(trainer);
//        }

//        // POST: Trainer/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(
//            int id,
//            TrainerViewModel model,
//            CancellationToken ct)
//        {
//            if (id != model.Id)
//                return BadRequest();

//            if (!ModelState.IsValid)
//                return View(model);

//            var result = await _trainerService.UpdateTrainerAsync(model, ct);

//            if (!result)
//            {
//                ModelState.AddModelError("", "Email or Phone already exists, or Trainer was not found.");
//                return View(model);
//            }

//            return RedirectToAction(nameof(Index));
//        }

//        // GET: Trainer/Delete/5
//        [HttpGet]
//        public async Task<IActionResult> Delete(int id, CancellationToken ct)
//        {
//            var trainer = await _trainerService.GetByIdAsync(id, ct);

//            if (trainer is null)
//                return NotFound();

//            return View(trainer);
//        }

//        // POST: Trainer/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(
//            int id,
//            CancellationToken ct)
//        {
//            var result = await _trainerService.DeleteTrainerAsync(id, ct);

//            if (!result)
//                return NotFound();

//            return RedirectToAction(nameof(Index));
//        }
//    }
//}

//namespace GymManagementSystem.Configurations
//{
//    public class TrainerController : Controller
//    {
//        private readonly ITrainerService _trainerService;

//        public TrainerController(ITrainerService trainerService)
//        {
//            _trainerService = trainerService;
//        }

//        // GET: Trainer
//        public async Task<IActionResult> Index(CancellationToken ct)
//        {
//            var trainers = await _trainerService.GetAllAsync(ct);

//            return View(trainers);
//        }

//        // GET: Trainer/Create
//        [HttpGet]
//        public IActionResult Create()
//        {
//            return View();
//        }

//        // POST: Trainer/Create
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Create(
//            TrainerViewModel model,
//            CancellationToken ct)
//        {
//            if (!ModelState.IsValid)
//                return View(model);

//            var result = await _trainerService.CreateTrainerAsync(model, ct);

//            if (!result)
//            {
//                ModelState.AddModelError("", "Email or Phone already exists.");
//                return View(model);
//            }

//            return RedirectToAction(nameof(Index));
//        }

//        // GET: Trainer/Details/5
//        [HttpGet]
//        public async Task<IActionResult> Details(int id, CancellationToken ct)
//        {
//            var trainer = await _trainerService.GetByIdAsync(id, ct);

//            if (trainer is null)
//                return NotFound();

//            return View(trainer);
//        }

//        // GET: Trainer/Edit/5
//        [HttpGet]
//        public async Task<IActionResult> Edit(int id, CancellationToken ct)
//        {
//            var trainer = await _trainerService.GetByIdAsync(id, ct);

//            if (trainer is null)
//                return NotFound();

//            return View(trainer);
//        }

//        // POST: Trainer/Edit/5
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Edit(
//            int id,
//            TrainerViewModel model,
//            CancellationToken ct)
//        {
//            if (id != model.Id)
//                return BadRequest();

//            if (!ModelState.IsValid)
//                return View(model);

//            var result = await _trainerService.UpdateTrainerAsync(model, ct);

//            if (!result)
//            {
//                ModelState.AddModelError("", "Email or Phone already exists, or Trainer was not found.");
//                return View(model);
//            }

//            return RedirectToAction(nameof(Index));
//        }

//        // GET: Trainer/Delete/5
//        [HttpGet]
//        public async Task<IActionResult> Delete(int id, CancellationToken ct)
//        {
//            var trainer = await _trainerService.GetByIdAsync(id, ct);

//            if (trainer is null)
//                return NotFound();

//            return View(trainer);
//        }

//        // POST: Trainer/Delete/5
//        [HttpPost, ActionName("Delete")]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> DeleteConfirmed(
//            int id,
//            CancellationToken ct)
//        {
//            var result = await _trainerService.DeleteTrainerAsync(id, ct);

//            if (!result)
//                return NotFound();

//            return RedirectToAction(nameof(Index));
//        }
//    }
//}
#endregion
