var app = angular.module("TutorialBoardModule", ["ngRoute","ngSanitize"]);

var pair = window.location.toString().split('/');
//var pairid = pair[0].split('/');

app.config(function ($routeProvider) {
    $routeProvider
        .when("/TutorialBoard/:courseid", {
            templateUrl: "/TutorialBoard/Views/CourseDetails.html",
            controller: "CourseDetailsController"
        })
        .when("/Chapter/:chapterid", {
            templateUrl: "/TutorialBoard/Views/ChapterDetails.html",
            controller: "CourseDetailsController"
        })
        .when("/TestDetails/:testcode", {
            templateUrl: "/TestBoardApp/Views/TestDetails.html",
            controller: "TestDetailsController"
        })
        .when("/Test/:testresultid", {
            templateUrl: "/TestBoardApp/Views/Test.html",
            controller: "TestController"
        })
        .when("/TestSummary/:testresultid", {
            templateUrl: "/TutorialBoard/Views/TestSummary.html",
            controller: "TestSummaryController"
        })
    .when("/NotFound/", {
        templateUrl: "TestBoardApp/Views/NotFound.html"
    })    
    .otherwise({ redirectTo: "/TutorialBoard/" + pair[pair.length - 1] })
});

