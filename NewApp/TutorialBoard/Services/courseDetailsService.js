(function () {
    var courseDetailsService = function ($http) {

      
        var getCourse = function (courseid) {
          
            return $http({
                method: "GET",
                url: "/api/courseapi/" + courseid

            }).then(function successCallback(response) {
               
                return response.data;

            }, function errorCallback(response) {
                alert("Error : " + response.data.ExceptionMessage);


            });
        };


        var getChapter = function (chapterid) {

            return $http.get("/api/getChapter/" + chapterid)
            .then(function (result) {
                return result.data;
            });


        };

      

        return {
            getCourse: getCourse,
            getChapter: getChapter
        };
       
       
    };
    
    var module = angular.module("TutorialBoardModule");
    module.factory("courseDetailsService", ["$http", courseDetailsService]);
}());