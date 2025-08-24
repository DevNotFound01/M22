// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDWhisperPlayerExistCheckPacket : IMessage<GDWhisperPlayerExistCheckPacket>
    {
        private static readonly MessageParser<GDWhisperPlayerExistCheckPacket> _parser = new MessageParser<GDWhisperPlayerExistCheckPacket>(() => new GDWhisperPlayerExistCheckPacket());
        
        public static MessageParser<GDWhisperPlayerExistCheckPacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDWhisperPlayerExistCheckPacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private bool is_gm_;
        public bool IsGm
        {
            get { return is_gm_; }
            set { is_gm_ = value; }
        }

        private Google.Protobuf.ByteString target_name_;
        public Google.Protobuf.ByteString TargetName
        {
            get { return target_name_; }
            set { target_name_ = value; }
        }

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        public GDWhisperPlayerExistCheckPacket Clone() { return new GDWhisperPlayerExistCheckPacket(this); }

        public GDWhisperPlayerExistCheckPacket(GDWhisperPlayerExistCheckPacket other) : this()
        {
            pid_ = other.pid_;
            is_gm_ = other.is_gm_;
            target_name_ = other.target_name_;
            message_ = other.message_;
        }

        public override bool Equals(object other) { return Equals(other as GDWhisperPlayerExistCheckPacket); }
        
        public bool Equals(GDWhisperPlayerExistCheckPacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDWhisperPlayerExistCheckPacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
