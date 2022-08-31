(function () {
    var EmailAccountController = function ($scope, eAccountService, $location, $routeParams) {

        var emailAccountList = function (data) {
            $scope.EmailAccountList = data;
        };

        var mapEamilAccount = function (data) {
            $scope.ExistingEmailAccount = data;
        };



        var emailAccount = {
            Id: null,
            DisplayName: null,
            Email: null,
            Host: null,
            UserName: null,
            Password: null,
            ConfirmedPassword: null,
            Port: null,
            IsEnableSsl: null,
            IsUseDefaultCredentials: null,
            IsDefault: null
        };

        $scope.emailAccount = emailAccount;

        $scope.insertNewEmailAccount = function (emailaccount) {

            eAccountService.insertNewEmailAccount(emailaccount)
                   .then(function (data) {
                       if (data) {
                           $scope.$parent.showMsgs = true;
                           $scope.$parent.msg = "Email Account added successfully!!";
                           $location.path("/EmailAccounts");
                       }
                   });
        };

        $scope.UpdateEmailAccount = function (emailaccount) {
            eAccountService.UpdateEmailAccount(emailaccount)
                   .then(function (data) {
                       if (data) {
                           $scope.$parent.showMsgs = true;
                           $scope.$parent.msg = "Email Account updated successfully!!";
                           $location.path("/EmailAccounts");
                       }
                   });
        };


        $scope.DeleteEmailAccount = function (emailAccountid) {
            if (confirm("Do you want to delete this Email Account?")) {
                eAccountService.DeleteEmailAccount(emailAccountid)
                       .then(function (data) {
                           if (data) {
                               $scope.$parent.showMsgs = true;
                               $scope.$parent.msg = "Email Account deleted successfully!!";

                               $scope.$parent.AdsCls = "";
                               $scope.$parent.EmailAccountCls = "active";
                               $scope.$parent.EmailLogCls = "";
                               $scope.$parent.SubjectCls = "";
                               $scope.$parent.LevelCls = "";
                               $scope.$parent.ContentCls = "";
                               $scope.$parent.CountriesCls = "";
                               $scope.$parent.Title = "Email Accounts Settings";
                           }
                       });
            }
        };

        $scope.getEmailAccountList = function () {

            $scope.$parent.AdsCls = "";
            $scope.$parent.EmailAccountCls = "active";
            $scope.$parent.EmailLogCls = "";
            $scope.$parent.SubjectCls = "";
            $scope.$parent.LevelCls = "";
            $scope.$parent.ContentCls = "";
            $scope.$parent.CountriesCls = "";
            $scope.$parent.Title = "Email Accounts Settings";

            eAccountService.getEmailAccountList().then(emailAccountList)
        };

        $scope.getEmailAccount = function () {
            //alert($routeParams.adsid);
            eAccountService.getEmailAccount($routeParams.emailaccountid).then(mapEamilAccount)
        };

        $scope.SetPage = function (pageindex) {
            //alert(pageindex);
            eAccountService.SetPage(pageindex).then(emailAccountList);
        };

        $scope.SetPageForLog = function (pageindex) {
            //alert(pageindex);

            $scope.$parent.AdsCls = "";
            $scope.$parent.EmailAccountCls = "";
            $scope.$parent.EmailLogCls = "active";
            $scope.$parent.SubjectCls = "";
            $scope.$parent.LevelCls = "";
            $scope.$parent.ContentCls = "";
            $scope.$parent.CountriesCls = "";
            $scope.$parent.Title = "Email Logs";

            eAccountService.SetPageForLog(pageindex).then(function (data) {
                $scope.EmailLogList = data;
            });
        };

        function convertDateToBindable(date) {
            var dateObj = new Date(date);
            var newdate = new Date(dateObj.getTime() + dateObj.getTimezoneOffset() * 60 * 1000);

            var offset = dateObj.getTimezoneOffset() / 60;
            var hours = dateObj.getHours();

            newdate.setHours(hours - offset);


            return newdate;//.getFullYear() + "-" + getTwoDigitString(newdate.getMonth()) + "-" + getTwoDigitString(newdate.getDate());
        }


        $scope.getEmailLogList = function () {
            //alert(pageindex);

            $scope.$parent.AdsCls = "";
            $scope.$parent.EmailAccountCls = "";
            $scope.$parent.EmailLogCls = "active";
            $scope.$parent.SubjectCls = "";
            $scope.$parent.LevelCls = "";
            $scope.$parent.ContentCls = "";
            $scope.$parent.CountriesCls = "";
            $scope.$parent.Title = "Email Logs";

            eAccountService.getEmailLogList().then(function (data) {
                $scope.EmailLogList = data;
            });
        };


        $scope.SendTestMail = function (adsrecordid) {
            //alert(pageindex);
            if (confirm("Do you want to send mail this Ads Record?")) {
                eAccountService.SendMail(adsrecordid).then(function (data) {
                    if (data) {
                        $scope.$parent.showMsgs = true;
                        $scope.$parent.msg = data;
                    }
                });
            }
        };


        //getAdsList();
    };
    app.controller("EmailAccountController", ["$scope", "eAccountService", "$location", "$routeParams", EmailAccountController]);

}());
