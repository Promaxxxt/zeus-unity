package com.zeus.bg;

import android.content.Context;
import android.content.pm.PackageManager;
import android.media.AudioFormat;
import android.media.AudioRecord;
import android.media.MediaRecorder;
import android.os.Build;
import java.util.Arrays;

public final class ZeusMicRecorder {
    private static volatile String lastError = "";
    private static int activeRate = 16000;
    private static Capture current;

    public static boolean hasPermission(Context ctx) {
        if (ctx == null) return false;
        return Build.VERSION.SDK_INT < 23 ||
            ctx.checkSelfPermission("android.permission.RECORD_AUDIO") == PackageManager.PERMISSION_GRANTED;
    }

    public static synchronized String getLastError() {
        return current != null && !current.error.isEmpty() ? current.error : lastError;
    }
    public static synchronized int getActiveRate() { return activeRate; }
    public static synchronized boolean isRecording() { return current != null && current.running; }

    // Each reader owns its buffer. A delayed read from a stopped session cannot
    // append microphone samples to a subsequent recording.
    private static final class Capture implements Runnable {
        final AudioRecord recorder;
        final short[] samples;
        final Thread thread;
        volatile boolean running = true;
        volatile String error = "";
        int used;

        Capture(AudioRecord recorder, int rate) {
            this.recorder = recorder;
            samples = new short[rate * 7];
            thread = new Thread(this, "ZeusMicRec");
            thread.setDaemon(true);
        }

        @Override public void run() {
            short[] block = new short[samples.length / 7 / 50]; // 20 ms
            int empty = 0;
            try {
                while (running) {
                    int n = recorder.read(block, 0, block.length);
                    if (!running) break;
                    if (n < 0) { error = "READ_" + n; break; }
                    if (n == 0) {
                        if (++empty >= 100) { error = "NO_DATA"; break; }
                        Thread.sleep(10);
                        continue;
                    }
                    empty = 0;
                    synchronized (this) {
                        int count = Math.min(n, samples.length - used);
                        System.arraycopy(block, 0, samples, used, count);
                        used += count;
                    }
                }
            } catch (Exception e) {
                if (running) error = "READ_" + e.getClass().getSimpleName();
            } finally {
                running = false;
            }
        }

        synchronized short[] take(int minimum) {
            if (used < minimum) return new short[0];
            short[] data = Arrays.copyOf(samples, used);
            used = 0;
            return data;
        }

        void stop() {
            running = false;
            try { recorder.stop(); } catch (RuntimeException ignored) {}
            try { thread.join(250); }
            catch (InterruptedException e) { Thread.currentThread().interrupt(); }
            recorder.release();
        }
    }

    public static synchronized boolean start(Context ctx) {
        cancel();
        lastError = "";
        if (!hasPermission(ctx)) { lastError = "NO_PERM"; return false; }
        int[] rates = {16000, 48000, 44100, 8000};
        int[] sources = { MediaRecorder.AudioSource.MIC, MediaRecorder.AudioSource.VOICE_RECOGNITION,
                          MediaRecorder.AudioSource.VOICE_COMMUNICATION, MediaRecorder.AudioSource.DEFAULT };
        for (int source : sources) {
            for (int rate : rates) {
                AudioRecord ar = null;
                try {
                    int min = AudioRecord.getMinBufferSize(rate, AudioFormat.CHANNEL_IN_MONO,
                                                            AudioFormat.ENCODING_PCM_16BIT);
                    if (min <= 0) continue;
                    ar = new AudioRecord(source, rate, AudioFormat.CHANNEL_IN_MONO,
                                         AudioFormat.ENCODING_PCM_16BIT, Math.max(min * 2, rate / 4));
                    if (ar.getState() != AudioRecord.STATE_INITIALIZED) continue;
                    ar.startRecording();
                    if (ar.getRecordingState() != AudioRecord.RECORDSTATE_RECORDING) {
                        lastError = "START_FAIL";
                        continue;
                    }
                    Capture next = new Capture(ar, rate);
                    next.thread.start();
                    current = next;
                    activeRate = rate;
                    lastError = "";
                    ar = null; // next owns this recorder now
                    return true;
                } catch (SecurityException e) {
                    lastError = "SEC_EXC";
                    return false;
                } catch (RuntimeException e) {
                    lastError = "INIT_" + e.getClass().getSimpleName();
                } finally {
                    if (ar != null) ar.release();
                }
            }
        }
        if (lastError.isEmpty()) lastError = "INIT_FAIL";
        return false;
    }

    private static Capture stopInternal() {
        Capture old = current;
        current = null;
        if (old != null) {
            old.stop();
            lastError = old.error;
        }
        return old;
    }
    public static synchronized void cancel() { stopInternal(); }
    public static synchronized short[] stopAndTakePcm16() {
        Capture old = stopInternal();
        return old == null ? new short[0] : old.take(1);
    }
    public static synchronized short[] pollLivePcm16() {
        return current == null ? new short[0] : current.take(activeRate / 6);
    }
}
