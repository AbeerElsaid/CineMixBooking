const {
    gsap,
    gsap: { registerPlugin, set, to, timeline },
    MorphSVGPlugin,
    Draggable,
} = window;

registerPlugin(MorphSVGPlugin, Draggable);

const AUDIO = {
    CLICK: new Audio("https://assets.codepen.io/605876/click.mp3"),
};

const ON = document.querySelector("#on");
const OFF = document.querySelector("#off");
const LOGIN_FORM = document.querySelector(".login-form");

let startX;
let startY;

const PROXY = document.createElement("div");

const CORDS = gsap.utils.toArray(".cords path");
const CORD_DURATION = 0.1;
const HIT = document.querySelector(".lamp__hit");
const DUMMY_CORD = document.querySelector(".cord--dummy");

if (HIT && DUMMY_CORD && LOGIN_FORM) {
    const ENDX = DUMMY_CORD.getAttribute("x2");
    const ENDY = DUMMY_CORD.getAttribute("y2");

    const RESET = () => {
        set(PROXY, {
            x: ENDX,
            y: ENDY,
        });
    };
    RESET();

    const STATE = {
        ON: false,
    };

    gsap.set([".cords", HIT], {
        x: -10,
    });

    gsap.set(".lamp__eye", {
        rotate: 180,
        transformOrigin: "50% 50%",
        yPercent: 50,
    });

    const CORD_TL = timeline({
        paused: true,
        onStart: () => {
            STATE.ON = !STATE.ON;
            set(document.documentElement, { "--on": STATE.ON ? 1 : 0 });

            // Pick a random glow color every time the cord is pulled
            const hue = gsap.utils.random(0, 359);
            set(document.documentElement, { "--shade-hue": hue });
            set(document.documentElement, { "--glow-color": `hsl(${hue}, 40%, 45%)` });
            set(document.documentElement, { "--glow-color-dark": `hsl(${hue}, 40%, 35%)` });

            set(".lamp__eye", {
                rotate: STATE.ON ? 0 : 180,
            });

            set([DUMMY_CORD, HIT], { display: "none" });
            set(CORDS[0], { display: "block" });
            AUDIO.CLICK.play();

            if (STATE.ON) {
                ON.setAttribute("checked", true);
                OFF.removeAttribute("checked");
                LOGIN_FORM.classList.add("active");
            } else {
                ON.removeAttribute("checked");
                OFF.setAttribute("checked", true);
                LOGIN_FORM.classList.remove("active");
            }
        },
        onComplete: () => {
            set([DUMMY_CORD, HIT], { display: "block" });
            set(CORDS[0], { display: "none" });
            RESET();
        },
    });

    for (let i = 1; i < CORDS.length; i++) {
        CORD_TL.add(
            to(CORDS[0], {
                morphSVG: CORDS[i],
                duration: CORD_DURATION,
                repeat: 1,
                yoyo: true,
            })
        );
    }

    Draggable.create(PROXY, {
        trigger: HIT,
        type: "x,y",
        onPress: (e) => {
            startX = e.x;
            startY = e.y;
        },
        onDrag: function () {
            set(DUMMY_CORD, {
                attr: {
                    x2: this.x,
                    y2: Math.max(400, this.y),
                },
            });
        },
        onRelease: function (e) {
            const DISTX = Math.abs(e.x - startX);
            const DISTY = Math.abs(e.y - startY);
            const TRAVELLED = Math.sqrt(DISTX * DISTX + DISTY * DISTY);
            to(DUMMY_CORD, {
                attr: { x2: ENDX, y2: ENDY },
                duration: CORD_DURATION,
                onComplete: () => {
                    if (TRAVELLED > 50) {
                        CORD_TL.restart();
                    } else {
                        RESET();
                    }
                },
            });
        },
    });

    gsap.set(".lamp", { display: "block" });
}

// ==================== OTP BOX HANDLING ====================
document.addEventListener("DOMContentLoaded", function () {
    const boxes = document.querySelectorAll(".otp-box");
    const hidden = document.getElementById("OtpCode");
    if (!boxes.length || !hidden) return;

    const updateHidden = function () {
        hidden.value = Array.from(boxes).map(function (b) { return b.value; }).join("");
    };

    boxes.forEach(function (box, idx) {
        box.addEventListener("input", function () {
            const cleaned = box.value.replace(/\D/g, "");
            box.value = cleaned ? cleaned.charAt(0) : "";
            updateHidden();
            if (box.value && idx < boxes.length - 1) {
                boxes[idx + 1].focus();
            }
        });

        box.addEventListener("keydown", function (e) {
            if (e.key === "Backspace" && !box.value && idx > 0) {
                boxes[idx - 1].focus();
            }
        });

        box.addEventListener("paste", function (e) {
            e.preventDefault();
            const data = ((e.clipboardData || window.clipboardData).getData("text") || "")
                .replace(/\D/g, "")
                .slice(0, boxes.length);
            if (!data) return;
            data.split("").forEach(function (ch, i) {
                if (boxes[i]) boxes[i].value = ch;
            });
            updateHidden();
            const last = Math.min(data.length, boxes.length) - 1;
            if (last >= 0) boxes[last].focus();
        });
    });

    const form = boxes[0].closest("form");
    if (form) {
        form.addEventListener("submit", function () {
            updateHidden();
        });
    }
});