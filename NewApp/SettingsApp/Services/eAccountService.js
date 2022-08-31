(function () {
    var eAccountService = function ($http) {
        var getEmailAccountList = function () {
            return $http({
                method: "GET",
                url: "/api/getEmailAccountList"
            }).then(function successCallback(response) {


                return response.data;

            }, function errorCallback(response) {
                // called asynchronously if an error occurs
                // or server returns response with an error status.
                alert("Error : " + response.data.ExceptionMessage);


            });
        };

        var SetPage = function (pageindex) {

            return $http.get("/api/SetPageForEmailAccount/" + pageindex)
            .then(function (result) {
                return result.data;
            }, function errorCallback(response) {
                // called asynchronously if an error occurs
                // or server returns response with an error status.
                alert("Error : " + response.data.ExceptionMessage);
            });

        };

        var SetPageForLog = function (pageindex) {

            return $http.get("/api/SetPageForEmailLog/" + pageindex)
            .then(function (result) {
                return result.data;
            }, function errorCallback(response) {
                // called asynchronously if an error occurs
                // or server returns response with an error status.
                alert("Error : " + response.data.ExceptionMessage);


            });

        };

        var getEmailAccount = function (emailaccountid) {

            return $http.get("/api/GetEmailAccountById/" + emailaccountid)
            .then(function (result) {
                return result.data;
            }, function errorCallback(response) {
                // called asynchronously if an error occurs
                // or server returns response with an error status.
                alert("Error : " + response.data.ExceptionMessage);


            });

        };

        var insertNewEmailAccount = function (emailAccount) {

            return $http.post("/api/InsertEmailAccount", emailAccount)
            .then(function (result) {
                return result.data;
            });


        };

        var UpdateEmailAccount = function (emailaccount) {

            return $http.post("/api/UpdateEmailAccount", emailaccount)
            .then(function (result) {
                return result.data;
            });


        };

        var DeleteEmailAccount = function (emailaccountid) {

            return $http.post("/api/DeleteEmailAccount/" + emailaccountid)
            .then(function (result) {
                return result.data;
            });


        };


        var SendTestMail = function (emailaccountid) {

            return $http.post("/api/SendTestMail/" + emailaccountid)
            .then(function (result) {
                return result.data;
            });


        };


        var getEmailLogList = function () {

            return $http.get("/api/getEmailLogs")
            .then(function (result) {
                return result.data;
            }, function errorCallback(response) {
                // called asynchronously if an error occurs
                // or server returns response with an error status.
                alert("Error : " + response.data.ExceptionMessage);


            });

        };


        return {
            getEmailAccountList: getEmailAccountList,
            SetPage: SetPage,
            insertNewEmailAccount: insertNewEmailAccount,
            getEmailAccount: getEmailAccount,
            UpdateEmailAccount: UpdateEmailAccount,
            DeleteEmailAccount: DeleteEmailAccount,
            SendTestMail: SendTestMail,
            getEmailLogList: getEmailLogList,
            SetPageForLog: SetPageForLog

        };


    };

    var module = angular.module("SettingAppModule");
    module.factory("eAccountService", ["$http", eAccountService]);
}());