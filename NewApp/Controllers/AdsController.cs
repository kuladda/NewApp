
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace NewApp.Controllers
{
    public class AdsController : Controller
    {
        private readonly NA.Services.Ads.IAdsService _adsService;
        public AdsController()
        {
            this._adsService = new NA.Services.Ads.AdsService();
        }

        [ChildActionOnly]
        public ActionResult VerticalAds()
        {
            var model = _adsService.GetAllAdsRecords().OrderBy(k => k.DisplayOrder).Where(k => k.IsHorizantal == false).ToList();
            return View(model);
        }

        [ChildActionOnly]
        public ActionResult HorizontalAds()
        {
            var model = _adsService.GetAllAdsRecords().OrderBy(k => k.DisplayOrder).Where(k => k.IsHorizantal == true).ToList();
            return View(model);
        }

        [ChildActionOnly]
        public ActionResult SquareAds()
        {
            var model = _adsService.GetAllAdsRecords().OrderBy(k=>k.DisplayOrder).Where(k => k.IsSquare == true).ToList();
            return View(model);
        }
	}
}