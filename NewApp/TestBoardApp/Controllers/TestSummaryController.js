(function () {
    var TestSummaryController = function ($scope, $location, TestSummaryService, $routeParams) {

        //var pair = window.location.toString().split('#');
        //var pairid = pair[0].split('/');

        function convertDateToBindable(date) {
            var dateObj = new Date(date);

            return dateObj.getFullYear() + "-" + getTwoDigitString(dateObj.getMonth()) + "-" + getTwoDigitString(dateObj.getDate());
        }

        var tests12 = function (data) {
            $scope.test1 = data;
            $scope.test1.CurrentDateTime = convertDateToBindable($scope.test1.CurrentDateTime);
            //alert(data.Title);
        };

        var f1 = function () {
            TestSummaryService.GetTestSummary($routeParams.testresultid).then(tests12);
        };


        f1();

    };
    app.controller("TestSummaryController", ["$scope", "$location", "TestSummaryService", "$routeParams", TestSummaryController]);

}());
