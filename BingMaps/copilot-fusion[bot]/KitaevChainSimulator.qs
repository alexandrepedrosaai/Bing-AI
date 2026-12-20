namespace MajoranaSim {

    open Microsoft.Quantum.Math;
    open Microsoft.Quantum.Arrays;
    open Microsoft.Quantum.Convert;
    open Microsoft.Quantum.Diagnostics;

    // ============================================================
    //  Kitaev Chain Simulator
    //  Full BdG Hamiltonian construction, diagonalization,
    //  Majorana extraction, parity evaluation, time evolution.
    // ============================================================

    // ------------------------------------------------------------
    // Utility: Create zero matrix
    // ------------------------------------------------------------
    function ZeroMatrix(n : Int) : Double[][] {
        return ConstantArray(n, ConstantArray(n, 0.0));
    }

    // ------------------------------------------------------------
    // Utility: Print matrix
    // ------------------------------------------------------------
    operation PrintMatrix(label : String, M : Double[][]) : Unit {
        Message($"Matrix: {label}");
        for (row in M) {
            Message($"{row}");
        }
    }

    // ------------------------------------------------------------
    // Build A matrix (normal hopping + chemical potential)
    // ------------------------------------------------------------
    function BuildAMatrix(N : Int, mu : Double, t : Double) : Double[][] {
        mutable A = ZeroMatrix(N);

        for (i in 0 .. N - 1) {
            set A w/= i <- A[i] w/  i <- -mu;

            if (i < N - 1) {
                set A w/= i <- A[i] w/ (i + 1) <- -t;
                set A w/= (i + 1) <- A[i + 1] w/ i <- -t;
            }
        }
        return A;
    }

    // ------------------------------------------------------------
    // Build B matrix (pairing)
    // ------------------------------------------------------------
    function BuildBMatrix(N : Int, delta : Double) : Double[][] {
        mutable B = ZeroMatrix(N);

        for (i in 0 .. N - 1) {
            if (i < N - 1) {
                set B w/= i <- B[i] w/ (i + 1) <- delta;
                set B w/= (i + 1) <- B[i + 1] w/ i <- -delta;
            }
        }
        return B;
    }

    // ------------------------------------------------------------
    // Build full BdG Hamiltonian (2N × 2N)
    // ------------------------------------------------------------
    function BuildBdG(A : Double[][], B : Double[][]) : Double[][] {
        let N = Length(A);
        let dim = 2 * N;

        mutable H = ZeroMatrix(dim);

        // Fill blocks
        for (i in 0 .. N - 1) {
            for (j in 0 .. N - 1) {
                set H w/= i <- H[i] w/ j <- A[i][j];
                set H w/= i <- H[i] w/ (j + N) <- B[i][j];
                set H w/= (i + N) <- H[i + N] w/ j <- -B[j][i];
                set H w/= (i + N) <- H[i + N] w/ (j + N) <- -A[j][i];
            }
        }

        return H;
    }

    // ------------------------------------------------------------
    // Diagonalize BdG Hamiltonian
    // ------------------------------------------------------------
    function Diagonalize(H : Double[][]) : (Double[], Double[][]) {
        let (evals, evecs) = DiagonalizeRealSymmetric(H);
        return (evals, evecs);
    }

    // ------------------------------------------------------------
    // Extract Majorana modes from eigenvectors
    // ------------------------------------------------------------
    function ExtractMajoranas(evals : Double[], evecs : Double[][], tol : Double) : (Double[], Double[][]) {
        let N = Length(evals);
        mutable zeroModes = new Double[0];
        mutable zeroVecs = new Double[][0];

        for (i in 0 .. N - 1) {
            if (Abs(evals[i]) < tol) {
                set zeroModes += [evals[i]];
                set zeroVecs += [evecs[i]];
            }
        }

        return (zeroModes, zeroVecs);
    }

    // ------------------------------------------------------------
    // Compute parity operator P = i γ_L γ_R
    // ------------------------------------------------------------
    function ComputeParity(gammaL : Double[], gammaR : Double[]) : Double {
        mutable sum = 0.0;
        for (i in 0 .. Length(gammaL) - 1) {
            set sum += gammaL[i] * gammaR[i];
        }
        return sum;
    }

    // ------------------------------------------------------------
    // Time evolution using BdG Hamiltonian
    // ------------------------------------------------------------
    function TimeEvolve(state : Double[], H : Double[][], dt : Double) : Double[] {
        let dim = Length(state);
        mutable newState = ConstantArray(dim, 0.0);

        for (i in 0 .. dim - 1) {
            mutable accum = 0.0;
            for (j in 0 .. dim - 1) {
                set accum += -dt * H[i][j] * state[j];
            }
            set newState w/= i <- state[i] + accum;
        }

        return newState;
    }

    // ------------------------------------------------------------
    // Main simulation entry point
    // ------------------------------------------------------------
    operation RunKitaevSimulation(N : Int, mu : Double, t : Double, delta : Double, tol : Double, dt : Double) : Unit {

        Message("=== Kitaev Chain Simulation Start ===");

        let A = BuildAMatrix(N, mu, t);
        let B = BuildBMatrix(N, delta);
        let H = BuildBdG(A, B);

        PrintMatrix("BdG Hamiltonian", H);

        let (evals, evecs) = Diagonalize(H);

        Message($"Eigenvalues: {evals}");

        let (zeroModes, zeroVecs) = ExtractMajoranas(evals, evecs, tol);

        Message($"Zero modes found: {zeroModes}");

        if (Length(zeroVecs) >= 2) {
            let gammaL = zeroVecs[0];
            let gammaR = zeroVecs[1];

            let parity = ComputeParity(gammaL, gammaR);
            Message($"Parity: {parity}");
        }

        Message("=== Simulation Complete ===");
    }
}
