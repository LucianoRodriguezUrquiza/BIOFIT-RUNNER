package com.biofit.runner.ble;

import android.bluetooth.BluetoothGatt;
import java.lang.reflect.Field;
import java.util.Map;

/**
 * Narrow adapter for the pinned UniBLE v0.1.1 Java plugin, which does not
 * expose connection priority. Only accesses an application-owned field;
 * no reflection into Android hidden APIs, no second GATT, no map mutation.
 * Fail soft if the pinned vendor implementation differs at runtime.
 */
public final class BiofitRunnerBlePriority {
    private BiofitRunnerBlePriority() {}

    // MTU submission is not confirmation; verify AXMTU from the server.
    public static String requestMtu(String deviceId, int rate) {
        if (rate != 100) return "NORMAL";
        if (deviceId == null || deviceId.isEmpty()) return "NO_ID";
        try {
            Class<?> type = Class.forName("com.unible.UniBlePlugin");
            Object plugin = type.getMethod("getInstance").invoke(null);
            Field field = type.getDeclaredField("connectedGatts");
            field.setAccessible(true);
            Object value = field.get(plugin);
            if (!(value instanceof Map)) return "MAP_NO";
            Object entry = ((Map<?, ?>) value).get(deviceId);
            if (!(entry instanceof BluetoothGatt)) return "GATT_NO";
            BluetoothGatt gatt = (BluetoothGatt) entry;
            if (gatt.getDevice() == null ||
                !deviceId.equalsIgnoreCase(gatt.getDevice().getAddress())) return "ID_NO";
            // True = request submitted, not confirmation of negotiated interval.
            return gatt.requestMtu(64)
                ? "MTU_SOLICITADO" : "MTU_RECHAZADO";
        } catch (SecurityException denied) {
            return "PERMISO_NO";
        } catch (ReflectiveOperationException | RuntimeException | LinkageError ex) {
            return "NO_DISPONIBLE_" + ex.getClass().getSimpleName();
        }
    }

    public static String request(String deviceId, int rate) {
        if (rate != 100) return "NORMAL";
        if (deviceId == null || deviceId.isEmpty()) return "NO_ID";
        try {
            Class<?> type = Class.forName("com.unible.UniBlePlugin");
            Object plugin = type.getMethod("getInstance").invoke(null);
            Field field = type.getDeclaredField("connectedGatts");
            field.setAccessible(true);
            Object value = field.get(plugin);
            if (!(value instanceof Map)) return "MAP_NO";
            Object entry = ((Map<?, ?>) value).get(deviceId);
            if (!(entry instanceof BluetoothGatt)) return "GATT_NO";
            BluetoothGatt gatt = (BluetoothGatt) entry;
            if (gatt.getDevice() == null ||
                !deviceId.equalsIgnoreCase(gatt.getDevice().getAddress())) return "ID_NO";
            // True = request submitted, not confirmation of negotiated interval.
            return gatt.requestConnectionPriority(BluetoothGatt.CONNECTION_PRIORITY_HIGH)
                ? "HIGH_SOLICITADO" : "HIGH_RECHAZADO";
        } catch (SecurityException denied) {
            return "PERMISO_NO";
        } catch (ReflectiveOperationException | RuntimeException | LinkageError ex) {
            return "NO_DISPONIBLE_" + ex.getClass().getSimpleName();
        }
    }
}
