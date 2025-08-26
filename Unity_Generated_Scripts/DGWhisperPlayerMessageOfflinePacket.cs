// Generated from protobuf
using Google.Protobuf;
using Google.Protobuf.Collections;
using Google.Protobuf.Reflection;
using System;

namespace network
{
    public sealed partial class DGWhisperPlayerMessageOfflinePacket : IMessage<DGWhisperPlayerMessageOfflinePacket>
    {
        private static readonly MessageParser<DGWhisperPlayerMessageOfflinePacket> _parser = new MessageParser<DGWhisperPlayerMessageOfflinePacket>(() => new DGWhisperPlayerMessageOfflinePacket());
        
        public static MessageParser<DGWhisperPlayerMessageOfflinePacket> Parser { get { return _parser; } }
        
        public static MessageDescriptor Descriptor { get { throw new NotImplementedException(); } }
        
        MessageDescriptor IMessage.Descriptor { get { return Descriptor; } }
        
        public DGWhisperPlayerMessageOfflinePacket() { OnConstruction(); }

        partial void OnConstruction();

        private uint pid_;
        public uint Pid
        {
            get { return pid_; }
            set { pid_ = value; }
        }

        private Google.Protobuf.ByteString message_;
        public Google.Protobuf.ByteString Message
        {
            get { return message_; }
            set { message_ = value; }
        }

        private uint target_pid_;
        public uint TargetPid
        {
            get { return target_pid_; }
            set { target_pid_ = value; }
        }

        private Google.Protobuf.ByteString target_name_;
        public Google.Protobuf.ByteString TargetName
        {
            get { return target_name_; }
            set { target_name_ = value; }
        }

        public DGWhisperPlayerMessageOfflinePacket Clone() { return new DGWhisperPlayerMessageOfflinePacket(this); }

        public DGWhisperPlayerMessageOfflinePacket(DGWhisperPlayerMessageOfflinePacket other) : this()
        {
            pid_ = other.pid_;
            message_ = other.message_;
            target_pid_ = other.target_pid_;
            target_name_ = other.target_name_;
        }

        public override bool Equals(object other) { return Equals(other as DGWhisperPlayerMessageOfflinePacket); }
        
        public bool Equals(DGWhisperPlayerMessageOfflinePacket other) { return other != null; }
        
        public override int GetHashCode() { return 1; }
        
        public override string ToString() { return JsonFormatter.ToDiagnosticString(this); }
        
        public void WriteTo(CodedOutputStream output) { /* Implementation needed */ }
        
        public int CalculateSize() { return 0; }
        
        public void MergeFrom(DGWhisperPlayerMessageOfflinePacket other) { /* Implementation needed */ }
        
        public void MergeFrom(CodedInputStream input) { /* Implementation needed */ }
        
    }
}
