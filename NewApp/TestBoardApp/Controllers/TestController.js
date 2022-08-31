(function () {
    var TestController = function ($scope, $interval, $location, TestService, $routeParams) {
       
        //var pair = window.location.toString().split('#');
        //var pairid = pair[0].split('/');

        function convertDateToBindable(date) {
            var dateObj = new Date(date);

            return dateObj.getFullYear() + "-" + getTwoDigitString(dateObj.getMonth()) + "-" + getTwoDigitString(dateObj.getDate());
        }
        $scope.RemainTime = 0;
        $scope.ss = 0;
        
        var tests12 = function (data) {
            $scope.test1 = data;
            $scope.test1.CurrentDateTime = convertDateToBindable($scope.test1.CurrentDateTime);
            

           
            //alert($scope.test1.TotalTime);
        };

        var f1 = function () {
           
            TestService.startPractice($routeParams.testresultid).then(tests12);
           
        };

        $scope.SelectOption = function (choice) {
            //alert(choice);
           
            TestService.SelectOption(choice).then(tests12);
           
            //if($scope.test1.NextButtonDisable)
            //{
            //    $location.path("/TestSummary/" + $scope.test1.TestResultId);
            //}
        };

        $scope.NextQuestion = function (test) {
            if (test.CurrentQuestion.SeletedChoice==null) {
                alert("Please select the option for this question!!");
            }
            else {
              
                TestService.NextQuestion(test).then(tests12);
               
            }
        };

        $scope.SkipQuestion = function (test) {
            
            TestService.NextQuestion(test).then(tests12);
            
        };

        $scope.PreviousQuestion = function (test) {
           
            TestService.PreviousQuestion(test).then(tests12);
            
        };

        $scope.FinishTest = function (testresultid) {
            if (confirm("Do you want to finish the test?")) {
                TestService.FinishTest(testresultid).then(function (data) {
                    $location.path("/TestSummary/" + data);
                });
            }
        };

        $scope.FinishTest1 = function (testresultid) {

            alert("Time out : Time limit is over?");
                TestService.FinishTest(testresultid).then(function (data) {
                    $location.path("/TestSummary/" + data);
                });
            
        };


        $scope.GetQuestion = function (testresultid, questionid) {
          
            TestService.getQuestion(testresultid, questionid).then(tests12);
          
        };

        function updateTime() {

            $scope.ss = $scope.ss + 1;
            if ($scope.ss == 60) {
                $scope.RemainTime = $scope.RemainTime + 1;
                $scope.ss = 0;
            }

            if ($scope.test1.IsTimeLimit) {
               
                //alert($scope.test1.TestResultId);
                if($scope.RemainTime==$scope.test1.TotalTime)
                {
                    $interval.cancel(intval);

                    
                    $scope.FinishTest1($scope.test1.TestResultId);
                }
               
            }
            

            //alert("Please select the option for this question!!");
        }

        var intval=$interval(updateTime, 1000);
        
        f1();

    };
    app.controller("TestController", ["$scope", "$interval", "$location", "TestService", "$routeParams", TestController]);
   
}());
