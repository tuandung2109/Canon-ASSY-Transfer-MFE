'use strict';

angular.module('requestApp')
  .controller('LoginCtrl', ['$scope', '$http', '$location', 'AuthService', function($scope, $http, $location, AuthService) {
    $scope.loginData = {};
    $scope.error = '';

    $scope.login = function() {
      $http.post('/api/auth/login', $scope.loginData)
        .then(function(response) {
          AuthService.saveUser(response.data);
          $scope.error = '';
          $location.path('/requests');
        })
        .catch(function() {
          $scope.error = 'Sai thông tin đăng nhập';
        });
    };
  }]);
