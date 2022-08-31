(function () {
    var TestDetailsController = function ($scope, $location, testDetailsService, $routeParams) {
        //var pair = window.location.toString().split('#');
        //var pairid = pair[0].split('/');
        
        var tests = function (data) {
            $scope.test = data;
        };

        var f = function () {
            testDetailsService.getTest($routeParams.testcode).then(tests)
            //testDetailsService.getTest(pairid[pairid.length - 1]).then(tests);
            //$scope.test = testDetailsService.getTest(pairid[pairid.length - 1]);
            //$log.info("Found Employee which contains - " + $scope.test.TestId);
            //$http({
            //    method: "GET",
            //    url: "/api/testapi/" + pairid[pairid.length-1]
               
            //}).then(function successCallback(response) {
                
            //    if (response.data.TestCode == "NotFound")
            //    {
            //        $location.path("/NotFound");
            //    }
            //    else {
                  
            //        $scope.test = response.data;
            //    }

            //}, function errorCallback(response) {
            //    // called asynchronously if an error occurs
            //    // or server returns response with an error status.
            //    alert("Error : " + response.data.ExceptionMessage);

               
            //});
        };

        $scope.StartPractice = function (test) {
            testDetailsService.StartPractice(test)
                .then(function (data) {                    
                    $location.path("/Test/" + data);
                });
        };

        f();
       
    };
    app.controller("TestDetailsController", ["$scope", "$location", "testDetailsService", "$routeParams", TestDetailsController]);
   
}());


