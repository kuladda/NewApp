(function () {
    var adsService = function ($http) {
        var getAdsList = function () {            
            return $http({
                method: "GET",
                url: "/api/getAdsList"
            }).then(function successCallback(response) {


                return response.data;

            }, function errorCallback(response) {
                // called asynchronously if an error occurs
                // or server returns response with an error status.
                alert("Error : " + response.data.ExceptionMessage);


            });
        };

        var SetPage = function (pageindex) {
            
            return $http.get("/api/SetPageForAds/" + pageindex)
            .then(function (result) {
                return result.data;
            }, function errorCallback(response) {
                // called asynchronously if an error occurs
                // or server returns response with an error status.
                alert("Error : " + response.data.ExceptionMessage);


            });
           
        };

        var getAds = function (adsid) {
           
            return $http.get("/api/GetAdsById/" + adsid)
            .then(function (result) {
                return result.data;
            }, function errorCallback(response) {
                // called asynchronously if an error occurs
                // or server returns response with an error status.
                alert("Error : " + response.data.ExceptionMessage);


            });

        };

        var insertNewAds = function (adsrecord) {

            return $http.post("/api/InsertAds", adsrecord)
            .then(function (result) {
                return result.data;
            });


        };

        var UpdateAds = function (adsrecord) {

            return $http.post("/api/UpdateAds", adsrecord)
            .then(function (result) {
                return result.data;
            });


        };

        var DeleteAds = function (adsrecordid) {

            return $http.post("/api/DeleteAds/" + adsrecordid)
            .then(function (result) {
                return result.data;
            });


        };


        var SendMail = function (adsrecordid) {

            return $http.post("/api/SendMail/" + adsrecordid)
            .then(function (result) {
                return result.data;
            });


        };
        

        return {
            getAdsList: getAdsList,
            SetPage: SetPage,
            insertNewAds: insertNewAds,
            getAds: getAds,
            UpdateAds: UpdateAds,
            DeleteAds: DeleteAds,
            SendMail: SendMail
           
        };


    };

    var module = angular.module("SettingAppModule");
    module.factory("adsService", ["$http", adsService]);
}());