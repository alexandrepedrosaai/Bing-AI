export interface Layer21Options { visible: boolean; opacity: number; }
export class Layer21 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer21Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
