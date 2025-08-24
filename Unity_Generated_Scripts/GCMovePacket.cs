// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GCMovePacket : IMessage<GCMovePacket>
    {
        private static readonly MessageParser<GCMovePacket> _parser = new MessageParser<GCMovePacket>(() => new GCMovePacket());
        
        public static MessageParser<GCMovePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GCMovePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint func_;
        public uint Func
        {
            get { return func_; }
            set { func_ = value; }
        }

        private uint arg_;
        public uint Arg
        {
            get { return arg_; }
            set { arg_ = value; }
        }

        private uint rot_;
        public uint Rot
        {
            get { return rot_; }
            set { rot_ = value; }
        }

        private uint vid_;
        public uint Vid
        {
            get { return vid_; }
            set { vid_ = value; }
        }

        private int x_;
        public int X
        {
            get { return x_; }
            set { x_ = value; }
        }

        private int y_;
        public int Y
        {
            get { return y_; }
            set { y_ = value; }
        }

        private uint time_;
        public uint Time
        {
            get { return time_; }
            set { time_ = value; }
        }

        private uint duration_;
        public uint Duration
        {
            get { return duration_; }
            set { duration_ = value; }
        }

        public GCMovePacket Clone() { return new GCMovePacket(this); }

        public GCMovePacket(GCMovePacket other) : this()
        {
            func_ = other.func_;
            arg_ = other.arg_;
            rot_ = other.rot_;
            vid_ = other.vid_;
            x_ = other.x_;
            y_ = other.y_;
            time_ = other.time_;
            duration_ = other.duration_;
        }

        public override bool Equals(object other) { return Equals(other as GCMovePacket); }
        
        public bool Equals(GCMovePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GCMovePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
