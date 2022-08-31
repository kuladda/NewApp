(function () {
    var AdsController = function ($scope, adsService, $location, $routeParams) {
        
        var adsList = function (data) {
            $scope.AdsList = data;
        };

        var mapAds = function (data) {
            $scope.ExistingAds = data;
        };

        

        var ads = {
            Id: null,
            Publisher:null,
            Height: null,
            Width: null,
            IsHorizontal: null,
            IsCodeAvailable: null,
            Link: null,
            HtmlCode: null,
            IsActive: null,
            DisplayOrder: null,
            IsSquare: null,
            Subject: null,
            IsMailable: null
        };

        $scope.Ads = ads;

        $scope.insertNewAds = function (adsrecord) {

            adsService.insertNewAds(adsrecord)
                   .then(function (data) {
                       if (data) {
                           $scope.$parent.showMsgs = true;
                           $scope.$parent.msg = "Ads record added successfully!!";
                           $location.path("/AdsList");
                       }
                   });
        };

        $scope.UpdateAds = function (adsrecord) {

            adsService.UpdateAds(adsrecord)
                   .then(function (data) {
                       if (data) {
                           $scope.$parent.showMsgs = true;
                           $scope.$parent.msg = "Ads record updated successfully!!";
                           $location.path("/AdsList");
                       }
                   });
        };


        $scope.DeleteAds = function (adsrecordid) {
            if (confirm("Do you want to delete this Ads Record?")) {
                adsService.DeleteAds(adsrecordid)
                       .then(function (data) {
                           if (data) {
                               $scope.$parent.showMsgs = true;
                               $scope.$parent.msg = "Ads record deleted successfully!!";
                           }
                       });
            }
        };

        $scope.getAdsList = function () {

            $scope.$parent.AdsCls = "active";
            $scope.$parent.EmailAccountCls = "";
            $scope.$parent.EmailLogCls = "";
            $scope.$parent.SubjectCls = "";
            $scope.$parent.LevelCls = "";
            $scope.$parent.ContentCls = "";
            $scope.$parent.CountriesCls = "";
            $scope.$parent.Title = "Ads Settings";

            adsService.getAdsList().then(adsList)
        };

        $scope.getAds = function () {
            //alert($routeParams.adsid);
            adsService.getAds($routeParams.adsid).then(mapAds)
        };

        $scope.SetPage = function (pageindex) {
            //alert(pageindex);
            adsService.SetPage(pageindex).then(adsList);
        };

        $scope.SendMail = function (adsrecordid) {
            //alert(pageindex);
            if (confirm("Do you want to send mail this Ads Record?")) {
                adsService.SendMail(adsrecordid).then(function (data) {
                    if (data) {
                        $scope.$parent.showMsgs = true;
                        $scope.$parent.msg = data;
                    }
                });
            }
        };


        //getAdsList();
    };
    app.controller("AdsController", ["$scope","adsService", "$location", "$routeParams", AdsController]);

}());
