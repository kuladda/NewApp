(function () {
    var testDetailsService = function ($http) {
      
        var getTest1 = function (testid) {
          
            return $http({
                method: "GET",
                url: "/api/testapi/" + testid

            }).then(function successCallback(response) {
               
                return response.data;

            }, function errorCallback(response) {
                // called asynchronously if an error occurs
                // or server returns response with an error status.
                alert("Error : " + response.data.ExceptionMessage);


            });
        };

        var StartPractice = function (test) {
           
            return $http.post("/api/StartPractice", test)
            .then(function (result) {               
                return result.data;
            });
                     
        };

        return {
            getTest: getTest1,
            StartPractice: StartPractice
        };
       
       
    };
    
    var module = angular.module("TutorialBoardModule");
    module.factory("testDetailsService", ["$http", testDetailsService]);
}());