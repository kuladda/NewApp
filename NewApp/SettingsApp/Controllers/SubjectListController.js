(function () {
    var SubjectController = function ($scope, $location, $routeParams) {
        var f = function () {

            $scope.$parent.AdsCls = "";
            $scope.$parent.EmailAccountCls = "";
            $scope.$parent.EmailLogCls = "";
            $scope.$parent.SubjectCls = "active";
            $scope.$parent.LevelCls = "";
            $scope.$parent.ContentCls = "";
            $scope.$parent.CountriesCls = "";
            $scope.$parent.Title = "Subject Settings";
        };
        f();

    };
    app.controller("SubjectController", ["$scope", "$location", "$routeParams", SubjectController]);

}());
