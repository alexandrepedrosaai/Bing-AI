export interface Layer25Options { visible: boolean; opacity: number; }
export class Layer25 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer25Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
