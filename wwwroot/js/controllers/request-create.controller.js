'use strict';

angular.module('requestApp')
  .controller('RequestCreateCtrl', ['$scope', '$location', 'AuthService', 'RequestService', function($scope, $location, AuthService, RequestService) {
    if (!AuthService.isAuthenticated()) {
      $location.path('/login');
      return;
    }

    $scope.form = {};
    $scope.error = '';

    $scope.submit = function() {
      RequestService.create($scope.form)
        .then(function() {
          $location.path('/requests');
        })
        .catch(function() {
          $scope.error = 'Không tạo được yêu cầu';
        });
    };
  }]);
