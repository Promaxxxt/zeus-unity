mergeInto(LibraryManager.library, {
  $ZeusWSState: {
    sockets: {},
    states: {},
    queues: {},
    current: {}
  },

  ZeusWS_Connect: function (id) {
    try {
      if (ZeusWSState.sockets[id]) {
        try { ZeusWSState.sockets[id].close(); } catch (e) {}
      }
      var proto = (window.location.protocol === "https:") ? "wss://" : "ws://";
      var url = proto + window.location.host + "/ws";
      var ws = new WebSocket(url);
      ws.binaryType = "arraybuffer";
      ZeusWSState.sockets[id] = ws;
      ZeusWSState.states[id] = 0; // 0=connecting, 1=open, 3=closed
      ZeusWSState.queues[id] = [];
      ZeusWSState.current[id] = null;

      ws.onopen = function () {
        ZeusWSState.states[id] = 1;
      };
      ws.onmessage = function (ev) {
        if (ev.data instanceof ArrayBuffer) {
          ZeusWSState.queues[id].push(new Uint8Array(ev.data));
        }
      };
      ws.onerror = function () {
        ZeusWSState.states[id] = 3;
      };
      ws.onclose = function () {
        ZeusWSState.states[id] = 3;
      };
    } catch (e) {
      ZeusWSState.states[id] = 3;
    }
  },

  ZeusWS_GetState: function (id) {
    var st = ZeusWSState.states[id];
    return (typeof st === "number") ? st : 3;
  },

  ZeusWS_Send: function (id, ptr, len) {
    var ws = ZeusWSState.sockets[id];
    if (!ws || ws.readyState !== 1) return;
    var slice = HEAPU8.slice(ptr, ptr + len);
    ws.send(slice.buffer);
  },

  ZeusWS_PopRecvLen: function (id) {
    var q = ZeusWSState.queues[id];
    if (!q || q.length === 0) {
      ZeusWSState.current[id] = null;
      return 0;
    }
    var arr = q.shift();
    ZeusWSState.current[id] = arr;
    return arr.length;
  },

  ZeusWS_CopyRecv: function (id, ptr, len) {
    var arr = ZeusWSState.current[id];
    if (!arr) return;
    HEAPU8.set(arr.subarray(0, len), ptr);
    ZeusWSState.current[id] = null;
  },

  ZeusWS_Close: function (id) {
    var ws = ZeusWSState.sockets[id];
    ZeusWSState.states[id] = 3;
    ZeusWSState.queues[id] = [];
    ZeusWSState.current[id] = null;
    if (ws) {
      try { ws.close(); } catch (e) {}
      ZeusWSState.sockets[id] = null;
    }
  }
});
