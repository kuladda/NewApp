(function () {
    var CourseDetailsController = function ($scope, $location, courseDetailsService, $routeParams) {        
        var courses = function (data) {
            $scope.Course = data;
        };

        var chapters = function (data) {
            $scope.Chapter = data;
        };

        $scope.LoadCourse = function () {
            courseDetailsService.getCourse($routeParams.courseid).then(courses)
        };

        $scope.LoadChapter = function () {                       
            courseDetailsService.getChapter($routeParams.chapterid).then(chapters)
        };
        
               
    };
    app.controller("CourseDetailsController", ["$scope", "$location", "courseDetailsService", "$routeParams", CourseDetailsController]);
   
}());


