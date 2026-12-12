export interface Layer23Options { visible: boolean; opacity: number; }
export class Layer23 {
  public constructor(public readonly gl: WebGL2RenderingContext, public options: Layer23Options) {}
  public render(): void { if (!this.options.visible) return; this.gl.enable(this.gl.DEPTH_TEST); }
}
