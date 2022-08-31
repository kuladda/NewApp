var app = angular.module("SettingAppModule", ["ngRoute", "ngSanitize"]);


app.config(function ($routeProvider) {
    $routeProvider
        .when("/AdsList", {
            templateUrl: "/SettingsApp/Views/AdsList.html",
            controller: "AdsController"
        })
        .when("/AdsNew", {
            templateUrl: "/SettingsApp/Views/AddNewAds.html",
            controller: "AdsController"
        })
        .when("/AdsUpdate/:adsid", {
            templateUrl: "/SettingsApp/Views/UpdateAds.html",
            controller: "AdsController"
        })
        .when("/EmailAccounts", {
            templateUrl: "/SettingsApp/Views/EmailAccounts.html",
            controller: "EmailAccountController"
        })
        .when("/NewEmailAccount", {
            templateUrl: "/SettingsApp/Views/NewEmailAccount.html",
            controller: "EmailAccountController"
        })
        .when("/UpdateEmailAccount/:emailaccountid", {
            templateUrl: "/SettingsApp/Views/UpdateEmailAccount.html",
            controller: "EmailAccountController"
        })
        .when("/EmailLogs", {
            templateUrl: "/SettingsApp/Views/EmailLogs.html",
            controller: "EmailAccountController"
        })
        .when("/AppMenus", {
            templateUrl: "/SettingsApp/Views/AppMenus.html",
            controller: "AppMenuController"
        })
        .when("/MenuNew", {
            templateUrl: "/SettingsApp/Views/NewAppMenu.html",
            controller: "AppMenuController"
        })
        .when("/SubjectList", {
            templateUrl: "/SettingsApp/Views/SubjectList.html",
            controller: "SubjectController"
        })
        .when("/SubjectNew/:subjectid", {
            templateUrl: "/SettingsApp/Views/AdsNew.html",
            controller: "SubjectController"
        })
        .when("/SubjectUpdate/:subjectid", {
            templateUrl: "/SettingsApp/Views/AdsUpdate.html",
            controller: "SubjectController"
        })

    .otherwise({ redirectTo: "/AdsList" })
});


app.controller('SettingAppController', ['$scope', '$location', SettingAppController]);

function SettingAppController($scope, $location) {
    $scope.AdsCls = "";
    $scope.EmailAccountCls = "";
    $scope.EmailLogCls = "";
    $scope.SubjectCls = "";
    $scope.LevelCls = "";
    $scope.ContentCls = "";
    $scope.CountriesCls = "";
    $scope.AppMenuLogCls = "";
    $scope.Title = "";
    $scope.msg = "";
    $scope.showMsgs = false;

    $scope.OnSubjectClick = function () {
        $scope.AdsCls = "";
        $scope.EmailAccountCls = "";
        $scope.EmailLogCls = "";
        $scope.SubjectCls = "active";
        $scope.LevelCls = "";
        $scope.ContentCls = "";
        $scope.CountriesCls = "";
        $scope.AppMenuLogCls = "";
        $scope.Title = "Subject Settings";
        //$location.path("/SubjectList");

    };
    $scope.OnEmailAccountClick = function () {
        $scope.AdsCls = "";
        $scope.EmailAccountCls = "active";
        $scope.EmailLogCls = "";
        $scope.SubjectCls = "";
        $scope.LevelCls = "";
        $scope.ContentCls = "";
        $scope.CountriesCls = "";
        $scope.AppMenuLogCls = "";
        $scope.Title = "Email Accounts Settings";
        //$location.path("/SubjectList");

    };
    $scope.OnEmailLogClick = function () {
        $scope.AdsCls = "";
        $scope.EmailAccountCls = "";
        $scope.EmailLogCls = "active";
        $scope.SubjectCls = "";
        $scope.LevelCls = "";
        $scope.ContentCls = "";
        $scope.CountriesCls = "";
        $scope.AppMenuLogCls = "";
        $scope.Title = "Email Logs";
        //$location.path("/SubjectList");

    };
    $scope.OnAdsClick = function () {
        $scope.AdsCls = "active";
        $scope.EmailAccountCls = "";
        $scope.EmailLogCls = "";
        $scope.SubjectCls = "";
        $scope.LevelCls = "";
        $scope.ContentCls = "";
        $scope.CountriesCls = "";
        $scope.AppMenuLogCls = "";
        $scope.Title = "Ads Settings";
        //$location.path("/AdsList/");
    };

    $scope.OnLevelClick = function () {
        $scope.AdsCls = "";
        $scope.EmailAccountCls = "";
        $scope.EmailLogCls = "";
        $scope.SubjectCls = "";
        $scope.LevelCls = "active";
        $scope.ContentCls = "";
        $scope.CountriesCls = "";
        $scope.AppMenuLogCls = "";
        $scope.Title = "Difficulty Level Settings";
    };
    $scope.OnContentClick = function () {
        $scope.AdsCls = "";
        $scope.EmailAccountCls = "";
        $scope.EmailLogCls = "";
        $scope.SubjectCls = "";
        $scope.LevelCls = "";
        $scope.ContentCls = "active";
        $scope.CountriesCls = "";
        $scope.AppMenuLogCls = "";
        $scope.Title = "Content Type Settings";
    };
    $scope.OnCountriesClick = function () {
        $scope.AdsCls = "";
        $scope.EmailAccountCls = "";
        $scope.EmailLogCls = "";
        $scope.SubjectCls = "";
        $scope.LevelCls = "";
        $scope.ContentCls = "";
        $scope.AppMenuLogCls = "";
        $scope.CountriesCls = "active";
        $scope.Title = "Country and State Settings";
    };
    $scope.OnAppMenuClick = function () {
        $scope.AdsCls = "";
        $scope.EmailAccountCls = "";
        $scope.EmailLogCls = "";
        $scope.SubjectCls = "";
        $scope.LevelCls = "";
        $scope.ContentCls = "";
        $scope.AppMenuLogCls = "active";
        $scope.CountriesCls = "";
        $scope.Title = "App Menu Settings";
    };
}
