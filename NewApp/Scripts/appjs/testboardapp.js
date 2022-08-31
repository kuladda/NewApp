var app = angular.module("TestBoardModule", ["ngRoute","ngSanitize"]);

var pair = window.location.toString().split('/');
//var pairid = pair[0].split('/');

app.config(function ($routeProvider) {
    $routeProvider
        .when("/TestDetails/:testcode", {
            templateUrl: "/TestBoardApp/Views/TestDetails.html",
            controller: "TestDetailsController"
        })
        .when("/Test/:testresultid", {
            templateUrl: "/TestBoardApp/Views/Test.html",
            controller: "TestController"
        })
        .when("/TestSummary/:testresultid", {
            templateUrl: "/TestBoardApp/Views/TestSummary.html",
            controller: "TestSummaryController"
        })
    .when("/NotFound/", {
        templateUrl: "TestBoardApp/Views/NotFound.html"
    })    
    .otherwise({ redirectTo: "/TestDetails/" + pair[pair.length - 1] })
});

