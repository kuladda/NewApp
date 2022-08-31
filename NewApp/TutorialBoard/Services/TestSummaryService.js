(function () {
    var TestSummaryService = function ($http) {
        var GetTestSummary = function (testresultid) {
            return $http({
                method: "GET",
                url: "/api/GetTestSummary/" + testresultid

            }).then(function successCallback(response) {


                return response.data;

            }, function errorCallback(response) {
                // called asynchronously if an error occurs
                // or server returns response with an error status.
                alert("Error : " + response.data.ExceptionMessage);


            });
        };


        return {
            GetTestSummary: GetTestSummary
        };


    };

    var module = angular.module("TutorialBoardModule");
    module.factory("TestSummaryService", ["$http", TestSummaryService]);
}());