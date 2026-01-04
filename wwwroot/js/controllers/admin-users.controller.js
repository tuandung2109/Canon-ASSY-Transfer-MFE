'use strict';

angular.module('requestApp')
  .controller('AdminUsersCtrl', ['$scope', '$location', 'AuthService', 'RequestService', function($scope, $location, AuthService, RequestService) {
    if (!AuthService.isAuthenticated()) {
      $location.path('/login');
      return;
    }

    $scope.current = AuthService.getUser();
    if ($scope.current.role !== 'ADMIN') {
      $location.path('/requests');
      return;
    }

    $scope.users = [];
    $scope.selected = null;
    $scope.error = '';

    $scope.load = function() {
      RequestService.getUsers()
        .then(function(response) {
          $scope.users = response.data;
        });
    };

    $scope.edit = function(user) {
      $scope.selected = angular.copy(user);
      $scope.error = '';
    };

    $scope.cancel = function() {
      $scope.selected = null;
    };

    $scope.save = function() {
      RequestService.updateUser($scope.selected.userId, $scope.selected)
        .then(function() {
          $scope.selected = null;
          $scope.load();
        })
        .catch(function() {
          $scope.error = 'Không thể lưu tài khoản';
        });
    };

    $scope.toggleActive = function() {
      $scope.selected.isActive = !$scope.selected.isActive;
    };

    $scope.load();
  }]);
