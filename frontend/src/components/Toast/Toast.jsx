
import { useEffect } from "react";

function Toast({ message, type = "success", onClose }) {

    useEffect(() => {
        if (!message) return;

        const timer = setTimeout(() => {
            onClose();
        }, 3000);

        return () => clearTimeout(timer);
    }, [message, onClose]);

    if (!message) return null;

    const isSuccess = type === "success";

    return (
        <div
            role="alert"
            style={{
                position: "fixed",
                top: "85px",
                right: "25px",
                zIndex: 99999,
                backgroundColor: "white",
                color: isSuccess ? "#198754" : "#dc3545",
                borderLeft: `5px solid ${isSuccess ? "#198754" : "#dc3545"}`,
                padding: "16px 20px",
                borderRadius: "8px",
                boxShadow: "0 4px 15px rgba(0,0,0,0.2)",
                minWidth: "280px"
            }}
        >
            <div style={{
                display: "flex",
                alignItems: "center",
                gap: "12px"
            }}>
                <strong>{message}</strong>

                <button
                    onClick={onClose}
                    style={{
                        marginLeft: "auto",
                        border: "none",
                        background: "none",
                        fontSize: "22px",
                        cursor: "pointer"
                    }}
                >
                    ×
                </button>
            </div>
        </div>
    );
}

export default Toast;
