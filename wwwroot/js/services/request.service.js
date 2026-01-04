'use strict';

angular.module('requestApp')
  .factory('RequestService', ['$http', 'AuthService', function($http, AuthService) {
    const baseUrl = '/api/requests';

    function buildParams(extra) {
      const user = AuthService.getUser();
      const params = extra || {};
      if (user) {
        params.role = user.role;
        params.userId = user.userId;
      }
      return { params: params };
    }

    return {
      list: function() {
        return $http.get(baseUrl, buildParams());
      },
      get: function(id) {
        return $http.get(baseUrl + '/' + id);
      },
      create: function(payload) {
        const user = AuthService.getUser();
        return $http.post(baseUrl + '?userId=' + user.userId, payload);
      },
      approve: function(id, action, comment) {
        const user = AuthService.getUser();
        return $http.post(baseUrl + '/' + id + '/approve?userId=' + user.userId, {
          action: action,
          comment: comment
        });
      },
      getUsers: function() {
        const user = AuthService.getUser();
        return $http.get(baseUrl + '/users', { params: { requesterRole: user.role } });
      },
      updateUser: function(userId, payload) {
        const user = AuthService.getUser();
        return $http.put(baseUrl + '/users/' + userId, payload, { params: { requesterRole: user.role } });
      }
    };
  }]);
