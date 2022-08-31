(function () {
    var TestService = function ($http) {
        var startPractice1 = function (testresultid) {
            return $http({
                method: "GET",
                url: "/api/GetQuestion/" + testresultid

            }).then(function successCallback(response) {
                
               
                return response.data;

            }, function errorCallback(response) {
                // called asynchronously if an error occurs
                // or server returns response with an error status.
                alert("Error : " + response.data.ExceptionMessage);


            });
        };

        var SelectOption = function (choice) {

            return $http.post("/api/SelectOption", choice)
            .then(function (result) {
                return result.data;
            });

           
        };

        var NextQuestion = function (test) {

            return $http.post("/api/NextQuestion", test)
            .then(function (result) {
                return result.data;
            });


        };

        var PreviousQuestion = function (test) {

            return $http.post("/api/PreviousQuestion", test)
            .then(function (result) {
                return result.data;
            });
        };

        var getQuestion = function (testresultid, questionid) {

            return $http.get("/api/getQuestionById/?testresultid=" + testresultid + "&questionid=" + questionid)
           .then(function (result) {
               return result.data;
           });
            
        };

        var FinishTest = function (testresultid) {
           
            return $http.get("/api/FinishTest/"+testresultid)
            .then(function (result) {
                return result.data;
            });


        };

        return {
            startPractice: startPractice1,
            SelectOption: SelectOption,
            NextQuestion: NextQuestion,
            PreviousQuestion: PreviousQuestion,
            FinishTest: FinishTest,
            getQuestion: getQuestion
        };


    };

    var module = angular.module("TutorialBoardModule");
    module.factory("TestService", ["$http", TestService]);
}());