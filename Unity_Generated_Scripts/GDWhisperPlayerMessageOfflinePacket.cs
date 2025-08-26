// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class GDWhisperPlayerMessageOfflinePacket : IMessage<GDWhisperPlayerMessageOfflinePacket>
    {
        private static readonly MessageParser<GDWhisperPlayerMessageOfflinePacket> _parser = new MessageParser<GDWhisperPlayerMessageOfflinePacket>(() => new GDWhisperPlayerMessageOfflinePacket());
        
        public static MessageParser<GDWhisperPlayerMessageOfflinePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public GDWhisperPlayerMessageOfflinePacket() { OnConstruction(); }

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

        private Google.Protobuf.ByteString name_;
        public Google.Protobuf.ByteString Name
        {
            get { return name_; }
            set { name_ = value; }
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

        public GDWhisperPlayerMessageOfflinePacket Clone() { return new GDWhisperPlayerMessageOfflinePacket(this); }

        public GDWhisperPlayerMessageOfflinePacket(GDWhisperPlayerMessageOfflinePacket other) : this()
        {
            pid_ = other.pid_;
            is_gm_ = other.is_gm_;
            name_ = other.name_;
            target_name_ = other.target_name_;
            message_ = other.message_;
        }

        public override bool Equals(object other) { return Equals(other as GDWhisperPlayerMessageOfflinePacket); }
        
        public bool Equals(GDWhisperPlayerMessageOfflinePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(GDWhisperPlayerMessageOfflinePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
